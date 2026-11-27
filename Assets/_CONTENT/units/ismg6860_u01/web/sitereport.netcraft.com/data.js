/* Authored observations. See _authoring/netcraft.md for provenance and scope. */
var NetcraftData = {
  networks: {
    shared: { owner: 'Ridgeway Hosting LLC', company: 'Ridgeway Hosting', country: 'United States' },
    legacy: { owner: 'Aspen Web Services LLC', company: 'Aspen Web Services', country: 'United States' }
  },
  reports: [
    { host: 'novasolutions.com', title: 'Nova Solutions', firstSeen: '2018-04-02', history: [
      { current: true, network: 'shared', os: 'Linux', server: 'nginx/1.24.0' },
      { date: '2025-08-19', ip: '203.0.113.50', network: 'legacy', os: 'Linux', server: 'Apache/2.4.54' }
    ] },
    { host: 'www.novasolutions.com', title: 'Nova Solutions - News', firstSeen: '2018-04-02', history: [
      { current: true, network: 'shared', os: 'Linux', server: 'nginx/1.24.0' },
      { date: '2025-08-19', ip: '203.0.113.51', network: 'legacy', os: 'Linux', server: 'Apache/2.4.54' }
    ] },
    { host: 'support.novasolutions.com', title: 'Nova Solutions Support', firstSeen: '2020-03-11', history: [
      { current: true, network: null, os: null, server: null }
    ] },
    { host: 'meridianworks.example', title: 'Meridian Works - Design and Illustration', firstSeen: '2021-06-07', history: [
      { current: true, network: 'shared', os: null, server: 'Apache/2.4.57' }
    ] }
  ]
};
if (typeof module !== 'undefined' && module.exports) module.exports = NetcraftData;
