(function (root) {
  'use strict';
  function normalizeHost(input) {
    var value = input.trim();
    if (!value || /\s/.test(value)) throw new Error('Enter a valid domain or HTTP/HTTPS URL.');
    var url;
    try { url = new URL(/^[a-z][a-z\d+.-]*:/i.test(value) ? value : 'https://' + value); }
    catch (_) { throw new Error('Enter a valid domain or HTTP/HTTPS URL.'); }
    var host = url.hostname.toLowerCase().replace(/\.$/, '');
    if (!/^https?:$/.test(url.protocol) || url.username || url.password || url.port || host.length > 253 ||
        !/^(?:[a-z\d](?:[a-z\d-]{0,61}[a-z\d])?\.)+[a-z]{2,63}$/.test(host)) {
      throw new Error('Enter a valid domain or HTTP/HTTPS URL without credentials or a port.');
    }
    return host;
  }
  function knownHost(host, data) {
    return data.knownDomains.some(function (domain) { return host === domain || host.endsWith('.' + domain); });
  }
  function search(input, mode, data) {
    if (mode !== 'site ends with' && mode !== 'site contains') throw new Error('Choose a supported search match.');
    var query = mode === 'site ends with' ? normalizeHost(input.replace(/^\*\./, '')) : input.trim().toLowerCase();
    if (!query || query.length > 253 || !/^[a-z\d.-]+$/.test(query)) throw new Error('Enter a domain or a hostname keyword using letters, digits, dots or hyphens.');
    var matches = data.reports.filter(function (report) {
      return mode === 'site contains' ? report.host.includes(query) : report.host === query || report.host.endsWith('.' + query);
    }).sort(function (a, b) { return a.host.localeCompare(b.host); });
    return { query: query, matches: matches, known: mode === 'site contains' || knownHost(query, data) };
  }
  function bindObservations(observations, shared) {
    var data = JSON.parse(JSON.stringify(observations));
    data.knownDomains = shared.zones.map(function (zone) { return zone.domain; });
    data.reports.forEach(function (report) {
      var zone = shared.zones.filter(function (entry) {
        return report.host === entry.domain || report.host.endsWith('.' + entry.domain);
      }).sort(function (a, b) { return b.domain.length - a.domain.length; })[0];
      if (!zone) throw new Error('Site report source data is unavailable.');
      report.organization = { name: zone.organization, domain: zone.domain };
      var ns = zone.records.find(function (record) { return record.owner === zone.domain && record.type === 'NS'; });
      report.organization.nameserver = ns ? ns.value : null;
      report.history.forEach(function (entry) {
        if (!entry.current) return;
        entry.date = zone.observed;
        ['A', 'AAAA', 'CNAME'].forEach(function (type) {
          var record = zone.records.find(function (record) { return record.owner === report.host && record.type === type; });
          entry[type === 'A' ? 'ip' : type === 'AAAA' ? 'ipv6' : 'alias'] = record ? record.value : null;
        });
      });
    });
    data.observedAt = data.reports[0].history[0].date;
    return data;
  }
  var api = { normalizeHost: normalizeHost, knownHost: knownHost, search: search, bindObservations: bindObservations };
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
  else root.NetcraftCore = api;
})(typeof window !== 'undefined' ? window : this);
