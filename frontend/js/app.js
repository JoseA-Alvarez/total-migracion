(function () {
  const token = sessionStorage.getItem('tl_token');
  if (!token) {
    window.location.href = 'index.html';
    return;
  }

  document.getElementById('user-label').textContent = sessionStorage.getItem('tl_user') || '';

  let file = null;
  let fileAes = null;

  const fileInput = document.getElementById('file-input');
  const fileAesInput = document.getElementById('file-aes-input');
  const statusEl = document.getElementById('status-message');

  document.getElementById('logout-btn').addEventListener('click', () => {
    sessionStorage.removeItem('tl_token');
    sessionStorage.removeItem('tl_user');
    window.location.href = 'index.html';
  });

  document.getElementById('select-file-btn').addEventListener('click', () => fileInput.click());
  document.getElementById('select-file-aes-btn').addEventListener('click', () => fileAesInput.click());

  fileInput.addEventListener('change', (event) => {
    const files = event.target.files;
    if (!files || !files.length) return;
    file = files[0];
    document.getElementById('file-name').textContent = file.name;
    document.getElementById('file-selected').hidden = false;
  });

  fileAesInput.addEventListener('change', (event) => {
    const files = event.target.files;
    if (!files || !files.length) return;
    fileAes = files[0];
    document.getElementById('file-aes-name').textContent = fileAes.name;
    document.getElementById('file-aes-selected').hidden = false;
  });

  function showStatus(message, isError) {
    statusEl.textContent = message;
    statusEl.hidden = false;
    statusEl.classList.toggle('error', !!isError);
  }

  async function postFileForDownload(url, theFile, downloadName) {
    const formData = new FormData();
    formData.append('file', theFile, theFile.name);

    const response = await fetch(url, {
      method: 'POST',
      headers: { Authorization: `Bearer ${token}` },
      body: formData,
    });

    if (response.status === 401) {
      sessionStorage.removeItem('tl_token');
      sessionStorage.removeItem('tl_user');
      window.location.href = 'index.html';
      return;
    }

    if (!response.ok) {
      const data = await response.json().catch(() => ({}));
      throw new Error(data.error || 'Error en la conversion');
    }

    const blob = await response.blob();
    const downloadUrl = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = downloadUrl;
    link.download = downloadName;
    link.click();
    window.URL.revokeObjectURL(downloadUrl);
  }

  document.getElementById('convert-btn').addEventListener('click', async () => {
    if (!file) return;
    try {
      await postFileForDownload('/api/total-logistic/convert-csv', file, `Convert - ${file.name}`);
      showStatus('Conversion completada correctamente.');
    } catch (err) {
      showStatus(err.message, true);
    }
  });

  document.getElementById('convert-ipsi-btn').addEventListener('click', async () => {
    if (!file) return;
    try {
      await postFileForDownload('/api/total-logistic/convert-csv-ipsi', file, `IPSI - ${file.name}`);
      showStatus('IPSI generado correctamente.');
    } catch (err) {
      showStatus(err.message, true);
    }
  });

  document.getElementById('convert-aes-btn').addEventListener('click', async () => {
    if (!fileAes) return;
    try {
      await postFileForDownload('/api/total-logistic/convert-aes-csv', fileAes, `Convert - ${fileAes.name}-c.zip`);
      showStatus('Conversion AES completada correctamente.');
    } catch (err) {
      showStatus(err.message, true);
    }
  });
})();
