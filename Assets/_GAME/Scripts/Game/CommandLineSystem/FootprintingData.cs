using System;
using System.Collections.Generic;

/// <summary>Unit-local observations shared by footprinting tools. No network requests are made.</summary>
[Serializable]
public sealed class FootprintingData
{
    public List<Zone> zones = new List<Zone>();
    public List<Resolver> resolvers = new List<Resolver>();
    public string wordlist;

    [Serializable]
    public sealed class Zone
    {
        public string domain;
        public string organization;
        public string observed;
        public bool allowAxfr;
        public string wildcardAddress;
        public List<Record> records = new List<Record>();
        public List<Source> sources = new List<Source>();
    }

    [Serializable]
    public sealed class Record
    {
        public string owner;
        public string type;
        public int ttl;
        public string value;
        public int preference;
    }

    [Serializable]
    public sealed class Source
    {
        public string name;
        public string status;
        public string error;
        public List<Finding> findings = new List<Finding>();
    }

    [Serializable]
    public sealed class Finding
    {
        public string type;
        public string value;
        public string url;
        public string collected;
    }

    [Serializable]
    public sealed class Resolver
    {
        public string address;
        public bool available;
    }
}
