// Community Events — client-side helpers

/**
 * Auto-submits a hidden login form after successful registration.
 * Called from Register.razor via Blazor JS interop after RegisterParticipantAsync succeeds.
 * This is the only reliable way to set the auth cookie from a Blazor Server circuit.
 */
window.submitAutoLogin = function (email, password) {
    const form = document.createElement('form');
    form.method  = 'POST';
    form.action  = '/account/login';
    form.style.display = 'none';

    const fields = { email, password, returnUrl: '/' };
    for (const [name, value] of Object.entries(fields)) {
        const input = document.createElement('input');
        input.type  = 'hidden';
        input.name  = name;
        input.value = value;
        form.appendChild(input);
    }

    document.body.appendChild(form);
    form.submit();
};

/**
 * Toggles a password input between plain-text and masked.
 * The button text switches between "Show" and "Hide".
 * @param {string} inputId - id of the <input type="password">
 * @param {HTMLElement} btn - the toggle button element (pass `this`)
 */
window.togglePassword = function (inputId, btn) {
    const input = document.getElementById(inputId);
    if (!input) return;

    if (input.type === 'password') {
        input.type = 'text';
        btn.textContent = 'Hide';
    } else {
        input.type = 'password';
        btn.textContent = 'Show';
    }
};
