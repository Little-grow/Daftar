// transaction-type-help.js
// Shows a short description whenever the user picks a transaction type.

(function () {
    var hints = window.transactionTypeHints || {
        '0': '✅ <strong>Give</strong> — You gave money to this person. Their balance increases (they owe you more).',
        '1': '🔴 <strong>Take</strong> — You took money from this person. Balance decreases (you owe them more).'
    };

    var sel  = document.getElementById('Type');
    var help = document.getElementById('typeHelp');

    if (!sel || !help) return;

    function update() {
        var v = sel.value;
        help.innerHTML = hints[v] || '';
        help.style.display = hints[v] ? 'block' : 'none';
    }

    sel.addEventListener('change', update);
    update(); // initialise on page load
}());
