using System;

namespace PipelineLab.Options;

public class ApiKeyOptions
    {
        public const string SectionName = "ApiKey";

        public string HeaderName {get ; set; } = "X-Api-Key";

        public string Key {get; set;} = string.Empty;
        public string[] ExcludedPaths {get; set;} = [];
    }
