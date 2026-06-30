#!/usr/bin/env node

/* eslint-disable no-console */
'use strict';

const fs = require('fs');
const path = require('path');

function parseArgs(argv) {
  const args = {};
  for (let i = 2; i < argv.length; i += 1) {
    const key = argv[i];
    if (!key.startsWith('--')) {
      continue;
    }

    const value = argv[i + 1];
    args[key.slice(2)] = value;
    i += 1;
  }

  return args;
}

function readJson(filePath) {
  const raw = fs.readFileSync(filePath, 'utf8');
  return JSON.parse(raw);
}

function clone(value) {
  return value == null ? value : JSON.parse(JSON.stringify(value));
}

function formatDdMm(date) {
  const d = String(date.getDate()).padStart(2, '0');
  const m = String(date.getMonth() + 1).padStart(2, '0');
  return `${d}-${m}`;
}

function valueOrDefault(value, fallback) {
  return value === undefined ? fallback : value;
}

function toNumber(value, fallback) {
  const num = Number(value);
  return Number.isFinite(num) ? num : fallback;
}

function normalizeWords(words) {
  if (Array.isArray(words)) {
    return words.map((w) => clone(w || {}));
  }

  if (words && typeof words === 'object') {
    return Object.values(words).map((w) => clone(w || {}));
  }

  return [];
}

function normalizeArrayLike(value) {
  if (Array.isArray(value)) {
    return value.map((item) => clone(item));
  }

  if (value && typeof value === 'object') {
    return Object.values(value).map((item) => clone(item));
  }

  return value;
}

function normalizeLevels(levels) {
  const source = Array.isArray(levels)
    ? levels
    : levels && typeof levels === 'object'
      ? Object.values(levels)
      : [];

  return source
    .map((level) => {
      const normalized = clone(level || {});
      normalized.words = normalizeWords(normalized.words);
      normalized.solutionOpenSymbols = normalizeArrayLike(normalized.solutionOpenSymbols);
      normalized.prior = toNumber(valueOrDefault(normalized.prior, 0), 0);
      return normalized;
    })
    .sort((a, b) => toNumber(a.prior, 0) - toNumber(b.prior, 0));
}

function normalizeTheme(theme, fallbackThemeIndex) {
  const normalized = clone(theme || {});
  normalized.levels = normalizeLevels(normalized.levels);
  normalized.prior = toNumber(valueOrDefault(normalized.prior, fallbackThemeIndex), fallbackThemeIndex);
  normalized.themeIndex = toNumber(valueOrDefault(normalized.themeIndex, normalized.prior), normalized.prior);
  return normalized;
}

function extractParseThemeFromReact(reactRoot) {
  try {
    const dataManagerPath = path.join(reactRoot, 'src', 'modules', 'data', 'DataManager.js');
    const source = fs.readFileSync(dataManagerPath, 'utf8');
    const match = source.match(/const\s+parseTheme\s*=\s*\(jsonStr\)\s*=>\s*\{[\s\S]*?\n\};/);

    if (!match) {
      return {
        fn: null,
        reason: 'parseTheme function not found in DataManager.js',
      };
    }

const wrapped = `
const Firebase = { logCrashlyticsMessage: () => {} };
const devLog = () => {};
${match[0]}
return parseTheme;
`;
    const fn = new Function(wrapped)();

    if (typeof fn !== 'function') {
      return {
        fn: null,
        reason: 'parseTheme extraction returned non-function',
      };
    }

    return {
      fn,
      reason: null,
    };
  } catch (error) {
    return {
      fn: null,
      reason: error && error.message ? error.message : String(error),
    };
  }
}

function extractThemesInitialStateFromReact(reactRoot) {
  try {
    const slicePath = path.join(
      reactRoot,
      'src',
      'store',
      'modes',
      'relaxMode',
      'themes',
      'slice.ts'
    );
    const source = fs.readFileSync(slicePath, 'utf8');
    const match = source.match(/const\s+initialState\s*:\s*IThemesRelax\s*=\s*(\{[\s\S]*?\n\});/);

    if (!match) {
      return {
        state: null,
        reason: 'initialState not found in themes/slice.ts',
      };
    }

    const state = new Function(`"use strict"; return (${match[1]});`)();

    if (!state || typeof state !== 'object') {
      return {
        state: null,
        reason: 'initialState extraction returned invalid object',
      };
    }

    return {
      state,
      reason: null,
    };
  } catch (error) {
    return {
      state: null,
      reason: error && error.message ? error.message : String(error),
    };
  }
}

function toPersistValue(value) {
  if (value === undefined) {
    return 'null';
  }

  const serialized = JSON.stringify(value);
  return serialized === undefined ? 'null' : serialized;
}

function buildPersistThemesRecord(theme, initialState) {
  const themeIndex = toNumber(valueOrDefault(theme.themeIndex, 0), 0);
  const state = {
    ...clone(initialState),
    theme,
    themeIndex,
    expectedIndex: themeIndex + 1,
    loopedIndex: -1,
    nextTheme: null,
    todayThemes: [
      {
        ...clone(theme),
        type: valueOrDefault(theme.type, 'gold'),
        themeIndex,
      },
    ],
    todayCompletedThemesCount: valueOrDefault(initialState.todayCompletedThemesCount, 0),
    activeTodayThemeIndex: valueOrDefault(initialState.activeTodayThemeIndex, 0),
    isThemesLoading: false,
    modeLevels: valueOrDefault(initialState.modeLevels, 0),
    modeWords: valueOrDefault(initialState.modeWords, 0),
    isNewGame: valueOrDefault(initialState.isNewGame, true),
    themesMapping: [],
    todayDate: formatDdMm(new Date()),
  };

  const persistThemes = {};
  Object.keys(state).forEach((key) => {
    persistThemes[key] = toPersistValue(state[key]);
  });

  return persistThemes;
}

function normalizeThemesCollection(rawThemes) {
  if (Array.isArray(rawThemes)) {
    return rawThemes.map((theme, index) => ({
      themeKey: String(theme && theme.key !== undefined ? theme.key : index),
      theme,
    }));
  }

  if (rawThemes && typeof rawThemes === 'object') {
    return Object.entries(rawThemes).map(([themeKey, theme]) => ({
      themeKey,
      theme,
    }));
  }

  return [];
}

function main() {
  const args = parseArgs(process.argv);
  const serverJsonPath = args['server-json'];
  const outputPath = args.output;
  const reactRoot = args['react-root'];

  if (!serverJsonPath || !outputPath) {
    console.error('Usage: node ThemePersistBuilder.node.js --server-json <path> --output <path> [--react-root <path>]');
    process.exit(2);
  }

  const root = readJson(serverJsonPath);
  const themesRaw = valueOrDefault(root.themes, root);
  const themeItems = normalizeThemesCollection(themesRaw);

  const parseThemeExtraction = reactRoot
    ? extractParseThemeFromReact(reactRoot)
    : { fn: null, reason: 'react root is not provided' };
  const initialStateExtraction = reactRoot
    ? extractThemesInitialStateFromReact(reactRoot)
    : { state: null, reason: 'react root is not provided' };

  const defaultInitialState = {
    theme: null,
    themeIndex: 0,
    expectedIndex: 0,
    loopedIndex: -1,
    nextTheme: null,
    todayDate: null,
    todayThemes: [],
    todayCompletedThemesCount: 0,
    activeTodayThemeIndex: 0,
    isThemesLoading: false,
    modeLevels: 0,
    modeWords: 0,
    isNewGame: true,
    themesMapping: [],
  };

  const initialState = initialStateExtraction.state || defaultInitialState;
  const parseThemeFn = parseThemeExtraction.fn;

  const themes = [];
  const warnings = [];

  if (!parseThemeFn && parseThemeExtraction.reason) {
    warnings.push(`React parseTheme extraction failed: ${parseThemeExtraction.reason}`);
  }
  if (!initialStateExtraction.state && initialStateExtraction.reason) {
    warnings.push(`React themes initialState extraction failed: ${initialStateExtraction.reason}`);
  }

  for (let i = 0; i < themeItems.length; i += 1) {
    const item = themeItems[i];
    const fallbackThemeIndex = i;
    const row = {
      themeKey: item.themeKey,
      themeIndex: fallbackThemeIndex,
      normalizedTheme: null,
      persistThemes: null,
      error: null,
      warnings: [],
    };

    try {
      const normalizedTheme = normalizeTheme(item.theme, fallbackThemeIndex);
      row.themeIndex = normalizedTheme.themeIndex;

      if (parseThemeFn) {
        const reParsed = parseThemeFn(JSON.stringify(normalizedTheme));
        if (!reParsed || typeof reParsed !== 'object') {
          row.warnings.push('parseTheme returned null or non-object, fallback to normalizedTheme');
        } else {
          row.normalizedTheme = reParsed;
        }
      }

      if (!row.normalizedTheme) {
        row.normalizedTheme = normalizedTheme;
      }

      row.persistThemes = buildPersistThemesRecord(row.normalizedTheme, initialState);
    } catch (error) {
      row.error = error && error.stack ? error.stack : String(error);
    }

    themes.push(row);
  }

  const result = {
    ok: true,
    generatedAtUtc: new Date().toISOString(),
    inputPath: serverJsonPath,
    reactRoot: reactRoot || null,
    usedReactParseTheme: Boolean(parseThemeFn),
    usedReactInitialThemesState: Boolean(initialStateExtraction.state),
    warnings,
    themes,
  };

  fs.mkdirSync(path.dirname(outputPath), { recursive: true });
  fs.writeFileSync(outputPath, JSON.stringify(result, null, 2), 'utf8');
}

main();
