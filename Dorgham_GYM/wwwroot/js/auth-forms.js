// Password validation for registration form
document.addEventListener('DOMContentLoaded', function() {
    const form = document.querySelector('.auth-form');
    const passwordInputs = document.querySelectorAll('input[type="password"]');
    const requirements = document.querySelectorAll('.password-checklist li');

    // Real-time password requirement validation
    if (passwordInputs.length > 0 && requirements.length > 0) {
        passwordInputs[0].addEventListener('input', function() {
            const pwd = this.value;
            
            // Check requirements using character patterns
            const checks = {
                length: pwd.length >= 8,
                uppercase: /[A-Z]/.test(pwd),
                lowercase: /[a-z]/.test(pwd),
                digit: /\d/.test(pwd),
                special: /[!@#$%^&*()_+\-=\[\]{};:'",.<>\/?\\|`~]/.test(pwd)
            };

            // Update UI for each requirement
            for (const key in checks) {
                const item = document.querySelector('[data-requirement="' + key + '"]');
                if (item) {
                    if (checks[key]) {
                        item.classList.add('requirement-met');
                        item.classList.remove('requirement-unmet');
                    } else {
                        item.classList.add('requirement-unmet');
                        item.classList.remove('requirement-met');
                    }
                }
            }
        });
    }

    // Form validation
    if (form) {
        form.addEventListener('submit', function(e) {
            if (!form.checkValidity()) {
                e.preventDefault();
                e.stopPropagation();
            }
            form.classList.add('was-validated');
        });
    }
});

// Login form validation
document.addEventListener('DOMContentLoaded', function() {
    const loginForm = document.querySelector('.auth-form');
    
    if (loginForm && !document.querySelector('.password-checklist')) {
        loginForm.addEventListener('submit', function(e) {
            if (!loginForm.checkValidity()) {
                e.preventDefault();
                e.stopPropagation();
            }
            loginForm.classList.add('was-validated');
        });
    }
});
