try {
  var p = JSON.parse(localStorage.getItem('wordspace.progress.v1') || 'null');
  if (p && p.theme && p.theme !== 'violet') {
    document.documentElement.dataset.theme = p.theme;
  }
} catch (e) {}
