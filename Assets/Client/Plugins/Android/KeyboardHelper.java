package com.severex.word.crossword.logic.puzzles.keyboard;

import android.app.Activity;
import android.graphics.Rect;
import android.os.Build;
import android.util.Log;
import android.view.View;
import android.view.WindowInsets;

import com.unity3d.player.UnityPlayer;

public final class KeyboardHelper {

    private static final String TAG = "KeyboardHelper";

    // Последняя стабильная высота клавиатуры
    private static int cachedKeyboardHeight = 0;

    // Кэш insets для API 30+
    private static WindowInsets cachedInsets;

    private static boolean initialized = false;

    // Порог для подавления флуктуаций (px)
    private static final int HEIGHT_EPSILON = 5;

    // Минимальная доля экрана, чтобы считать, что клавиатура показана
    private static final float LEGACY_THRESHOLD_RATIO = 0.15f;

    private KeyboardHelper() { }

    // =========================
    // PUBLIC API (Unity)
    // =========================

    public static int getKeyboardHeight() {
        Activity activity = UnityPlayer.currentActivity;
        if (activity == null) {
            Log.e(TAG, "Activity is null");
            return cachedKeyboardHeight;
        }

        if (!initialized) {
            init(activity);
        }

        int newHeight = Build.VERSION.SDK_INT >= Build.VERSION_CODES.R
                ? getHeightModern(activity)
                : getHeightLegacy(activity);

        // Фильтрация шумов
        if (Math.abs(newHeight - cachedKeyboardHeight) > HEIGHT_EPSILON) {
            cachedKeyboardHeight = newHeight;
            Log.d(TAG, "Keyboard height updated: " + cachedKeyboardHeight);
        }

        return cachedKeyboardHeight;
    }

    // =========================
    // INIT
    // =========================

    private static void init(Activity activity) {
        if (initialized) return;

        activity.runOnUiThread(() -> {
            View decorView = activity.getWindow().getDecorView();

            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
                // Первичное значение
                cachedInsets = decorView.getRootWindowInsets();

                // Подписка на изменения
                decorView.setOnApplyWindowInsetsListener((v, insets) -> {
                    cachedInsets = insets;
                    return v.onApplyWindowInsets(insets);
                });
            }

            initialized = true;
            Log.d(TAG, "KeyboardHelper initialized");
        });
    }

    // =========================
    // API 30+
    // =========================

    private static int getHeightModern(Activity activity) {
        if (cachedInsets == null) {
            View decorView = activity.getWindow().getDecorView();
            cachedInsets = decorView.getRootWindowInsets();
            if (cachedInsets == null) return 0;
        }

        int ime = cachedInsets.getInsets(WindowInsets.Type.ime()).bottom;
        int nav = cachedInsets.getInsets(WindowInsets.Type.navigationBars()).bottom;

        // Клавиатура перекрывает навигацию
        if (ime > nav) {
            return ime;
        }

        // Gesture navigation или частичное перекрытие
        if (ime > 0) {
            return Math.max(0, ime - nav);
        }

        return 0;
    }

    // =========================
    // API < 30
    // =========================

    private static int getHeightLegacy(Activity activity) {
        View decorView = activity.getWindow().getDecorView();

        Rect rect = new Rect();
        decorView.getWindowVisibleDisplayFrame(rect);

        int screenHeight = decorView.getHeight();
        int visibleHeight = rect.bottom - rect.top;
        int diff = screenHeight - visibleHeight;

        int threshold = (int) (screenHeight * LEGACY_THRESHOLD_RATIO);
        if (diff <= threshold) {
            return 0;
        }

        int navBarHeight = getNavigationBarHeight(activity);

        // Если навбар скрыт (gesture navigation) — diff это чистая клавиатура
        if (!hasNavigationBar(activity)) {
            return diff;
        }

        // Вычитаем навбар только если разница адекватная
        if (diff > navBarHeight) {
            return diff - navBarHeight;
        }

        return diff;
    }

    // =========================
    // HELPERS
    // =========================

    private static int getNavigationBarHeight(Activity activity) {
        int id = activity.getResources().getIdentifier(
                "navigation_bar_height", "dimen", "android");

        if (id > 0) {
            return activity.getResources().getDimensionPixelSize(id);
        }
        return 0;
    }

    private static boolean hasNavigationBar(Activity activity) {
        int id = activity.getResources().getIdentifier(
                "config_showNavigationBar", "bool", "android");

        return id > 0 && activity.getResources().getBoolean(id);
    }
}
