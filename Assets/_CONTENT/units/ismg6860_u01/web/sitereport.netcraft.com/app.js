(function () {
  'use strict';
  var data;
  var core = NetcraftCore;
  var isSearch = document.body.dataset.view === 'search';
  var input = document.getElementById('query');
  var result = document.getElementById('result');
  var params = new URLSearchParams(window.location.search);
  var searchPage = '../searchdns.netcraft.com/index.html';
  var reportPage = '../sitereport.netcraft.com/index.html';
  var restriction = document.getElementById('restriction');

  function element(tag, text, parent, className) {
    var node = document.createElement(tag);
    if (text != null) node.textContent = text;
    if (className) node.className = className;
    if (parent) parent.appendChild(node);
    return node;
  }
  function link(text, href, parent) { var node = element('a', text, parent); node.href = href; return node; }
  function message(text, error) { element('p', text, result, 'message' + (error ? ' error' : '')); }
  function table(title, headings) {
    element('h2', title, result);
    var wrapper = element('div', null, result, 'table-scroll');
    var tableNode = element('table', null, wrapper, headings ? '' : 'details');
    tableNode.setAttribute('aria-label', title);
    if (headings) {
      var row = element('tr', null, element('thead', null, tableNode));
      headings.forEach(function (heading) { var cell = element('th', heading, row); cell.scope = 'col'; });
    }
    return element('tbody', null, tableNode);
  }
  function detail(body, label, value) {
    var row = element('tr', null, body);
    var heading = element('th', label, row); heading.scope = 'row';
    return element('td', value || 'Unknown', row);
  }
  function searchUrl(query, mode) { return searchPage + '?host=' + encodeURIComponent(query) + '&restriction=' + encodeURIComponent(mode); }
  function renderReport(raw) {
    var host = core.normalizeHost(raw);
    input.value = host;
    document.getElementById('title').textContent = 'Site report for ' + host;
    document.title = 'Site report for ' + host + ' | Netcraft';
    var returnQuery = params.get('from');
    var returnMode = params.get('match');
    if (returnQuery && (returnMode === 'site ends with' || returnMode === 'site contains')) link('Return to Search DNS', searchUrl(returnQuery, returnMode), result);
    var report = data.reports.find(function (entry) { return entry.host === host; });
    if (!report) {
      message(core.knownHost(host, data) ? 'No site report is available for this hostname in the recorded index.' : 'No local data is available for this target. This is not a DNS lookup result.');
      return;
    }
    var organization = report.organization;
    var current = report.history[0];
    var network = data.networks[current.network] || {};
    element('p', 'Report observed: ' + current.date, result, 'muted');
    var background = table('Background');
    detail(background, 'Site title', report.title);
    detail(background, 'Date first seen', report.firstSeen);
    detail(background, 'Organisation', organization.name);
    var networkTable = table('Network');
    detail(networkTable, 'Site', host);
    detail(networkTable, 'IPv4 address', current.ip);
    detail(networkTable, 'IPv6 address', current.ipv6);
    if (current.alias) detail(networkTable, 'DNS alias', current.alias);
    detail(networkTable, 'Netblock Owner', network.owner);
    detail(networkTable, 'Hosting company', network.company);
    detail(networkTable, 'Hosting country', network.country);
    var domainCell = detail(networkTable, 'Domain', ' ');
    link(organization.domain, searchUrl(organization.domain, 'site ends with'), domainCell);
    detail(networkTable, 'Nameserver', organization.nameserver);
    var history = table('Hosting History', ['Netblock Owner', 'IP address', 'OS', 'Web Server', 'Last seen']);
    report.history.forEach(function (observation) {
      var row = element('tr', null, history);
      [(data.networks[observation.network] || {}).owner, observation.ip, observation.os, observation.server, observation.date].forEach(function (value) { element('td', value || 'Unknown', row); });
    });
    var technology = table('Site Technology');
    detail(technology, 'Web server', current.server);
    detail(technology, 'Operating system', current.os);
    element('p', 'Technology observations are inferred from server responses. Unknown indicates information was not available. Hosting history contains dated observations, not a record of continuous availability.', result, 'muted');
  }
  function renderSearch(raw, mode) {
    var found = core.search(raw, mode, data);
    input.value = found.query;
    if (!found.matches.length) {
      message(found.known ? 'No sites found matching your query in the recorded index.' : 'No local index coverage is available for this domain. This does not establish that the domain has no hosts.');
      return;
    }
    element('p', found.matches.length + ' sites found.', result);
    var body = table('Search results', ['Site', 'First seen', 'Site report']);
    found.matches.forEach(function (report) {
      var row = element('tr', null, body);
      element('td', report.host, row);
      element('td', report.firstSeen, row);
      link('Site report for ' + report.host, reportPage + '?url=' + encodeURIComponent(report.host) + '&from=' + encodeURIComponent(found.query) + '&match=' + encodeURIComponent(mode), element('td', null, row));
    });
    element('p', 'Hostname index observed: ' + data.observedAt + '. These results are indexed site observations, not a DNS zone transfer or a complete zone listing.', result, 'muted');
  }
  function render(raw, mode) {
    result.replaceChildren();
    document.getElementById('title').textContent = isSearch ? 'Search DNS' : 'Site Report';
    document.title = (isSearch ? 'Search DNS' : 'Site Report') + ' | Netcraft';
    try { if (isSearch) renderSearch(raw, mode); else renderReport(raw); }
    catch (error) { message(error.message, true); }
  }
  document.getElementById('lookup').addEventListener('submit', function (event) {
    event.preventDefault();
    try {
      if (isSearch) {
        var found = core.search(input.value, restriction.value, data);
        window.location.href = searchUrl(found.query, restriction.value);
      } else window.location.href = reportPage + '?url=' + encodeURIComponent(core.normalizeHost(input.value));
    } catch (error) {
      result.replaceChildren();
      document.getElementById('title').textContent = isSearch ? 'Search DNS' : 'Site Report';
      document.title = (isSearch ? 'Search DNS' : 'Site Report') + ' | Netcraft';
      message(error.message, true);
    }
  });
  var submit = document.querySelector('button[type="submit"]');
  submit.disabled = true;
  fetch('../sitereport.netcraft.com/dns-data.json').then(function (response) {
    if (!response.ok) throw new Error('Source data unavailable');
    return response.json();
  }).then(function (shared) {
    data = core.bindObservations(NetcraftData, shared);
    submit.disabled = false;
    if (isSearch && params.has('restriction')) restriction.value = params.get('restriction');
    var initial = params.get(isSearch ? 'host' : 'url');
    if (initial !== null) { input.value = initial; render(initial, restriction ? restriction.value : null); }
  }).catch(function () {
    result.replaceChildren();
    message('Recorded source data is unavailable. No lookup was performed. Reopen this page to retry.', true);
  });
})();
