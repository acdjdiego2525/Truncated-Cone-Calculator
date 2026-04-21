const form = document.getElementById('coneForm');
const errorMsg = document.getElementById('errorMsg');
const emptyState = document.getElementById('emptyState');
const resultBox = document.getElementById('resultBox');
const volumeValue = document.getElementById('volumeValue');
const volumeUnit = document.getElementById('volumeUnit');
const slantValue = document.getElementById('slantValue');
const lateralValue = document.getElementById('lateralValue');
const totalValue = document.getElementById('totalValue');
const formulaSub = document.getElementById('formulaSub');
const resetBtn = document.getElementById('resetBtn');

form.addEventListener('submit', async (e) => {
  e.preventDefault();
  errorMsg.textContent = '';

  const bottomRadius = parseFloat(document.getElementById('bottomRadius').value);
  const topRadius = parseFloat(document.getElementById('topRadius').value);
  const height = parseFloat(document.getElementById('height').value);
  const unit = document.getElementById('unit').value;

  if (!Number.isFinite(bottomRadius) || !Number.isFinite(topRadius) || !Number.isFinite(height)) {
    errorMsg.textContent = 'Please enter valid numeric values.';
    return;
  }

  try {
    const res = await fetch('/api/calculate', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ bottomRadius, topRadius, height, unit })
    });

    if (!res.ok) {
      const err = await res.json().catch(() => ({ error: 'Calculation failed.' }));
      errorMsg.textContent = err.error || 'Calculation failed.';
      return;
    }

    const data = await res.json();

    const u = data.unit || 'units';
    volumeValue.textContent = formatNumber(data.volume);
    volumeUnit.innerHTML = `${u}&sup3;`;
    slantValue.textContent = `${formatNumber(data.slantHeight)} ${u}`;
    lateralValue.textContent = `${formatNumber(data.lateralArea)} ${u}\u00B2`;
    totalValue.textContent = `${formatNumber(data.totalSurfaceArea)} ${u}\u00B2`;

    formulaSub.innerHTML =
      `V = (1/3) &times; &pi; &times; ${height} &times; (${bottomRadius}&sup2; + ${bottomRadius}&middot;${topRadius} + ${topRadius}&sup2;) ` +
      `&approx; <strong>${formatNumber(data.volume)} ${u}\u00B3</strong>`;

    emptyState.classList.add('hidden');
    resultBox.classList.remove('hidden');
  } catch (err) {
    errorMsg.textContent = 'Could not reach the calculator service. Make sure the app is running.';
  }
});

resetBtn.addEventListener('click', () => {
  form.reset();
  errorMsg.textContent = '';
  resultBox.classList.add('hidden');
  emptyState.classList.remove('hidden');
});

function formatNumber(n) {
  if (n === null || n === undefined || Number.isNaN(n)) return '—';
  return Number(n).toLocaleString(undefined, { maximumFractionDigits: 4 });
}
