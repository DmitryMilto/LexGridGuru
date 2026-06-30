namespace Editor.NPMPublisher.Constants
{
    public abstract class PublisherConstants
    {
        public const string PackageJsonFileName = "package.json";
        public const string ModulesRootPath = "Assets/Modules";
        public const string OutPackagesRootPath = "Output/Packages/";

        // public const string ServerUrl = "http://localhost:8081/repository/unity-hosted/"; // localHost
        public const string ServerUrl = "http://176.9.79.157:4873/"; // severexServer

        public const string NpmCommand = "npm";
        public const string PublishCommand = "publish";
        public const string LoginCommand = "login";
        public const string ViewCommand = "view";
        public const string WhoamiCommand = "whoami";
        public const string PackCommand = "pack";
    }
}