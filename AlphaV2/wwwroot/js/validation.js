
function validateProjectForm() {
    const form = document.getElementById('projectForm');
    if (!form) return false;

    let isValid = true;
    const errors = [];

    const projectName = form.querySelector('[name="ProjectName"]');
    if (!projectName.value.trim()) {
        errors.push('Project name is required');
        isValid = false;
    } else if (projectName.value.length < 3 || projectName.value.length > 100) {
        errors.push('Project name must be between 3 and 100 characters');
        isValid = false;
    }

    const description = form.querySelector('[name="Description"]');
    if (description.value.length > 500) {
        errors.push('Description cannot exceed 500 characters');
        isValid = false;
    }

    const startDate = new Date(form.querySelector('[name="StartDate"]').value);
    const endDate = new Date(form.querySelector('[name="EndDate"]').value);
    if (endDate < startDate) {
        errors.push('End date must be after start date');
        isValid = false;
    }

    const budget = form.querySelector('[name="Budget"]');
    if (!budget.value || parseFloat(budget.value) < 0) {
        errors.push('Budget must be a positive number');
        isValid = false;
    }

    const clientName = form.querySelector('[name="ClientName"]');
    if (!clientName.value.trim()) {
        errors.push('Client name is required');
        isValid = false;
    }

    const imageFile = form.querySelector('input[type="file"]');
    if (imageFile && imageFile.files.length > 0) {
        const file = imageFile.files[0];
        const validTypes = ['image/jpeg', 'image/png', 'image/gif'];
        const maxSize = 5 * 1024 * 1024;

        if (!validTypes.includes(file.type)) {
            errors.push('Project image must be a JPEG, PNG, or GIF file');
            isValid = false;
        }
        if (file.size > maxSize) {
            errors.push('Project image must be less than 5MB');
            isValid = false;
        }
    }

    const errorContainer = document.getElementById('formErrors');
    if (errorContainer) {
        errorContainer.innerHTML = '';
        if (errors.length > 0) {
            const errorList = document.createElement('ul');
            errors.forEach(error => {
                const li = document.createElement('li');
                li.textContent = error;
                errorList.appendChild(li);
            });
            errorContainer.appendChild(errorList);
        }
    }

    return isValid;
}

function validateMemberForm() {
    const form = document.getElementById('memberForm');
    if (!form) return false;

    let isValid = true;
    const errors = [];

    const firstName = form.querySelector('[name="FirstName"]');
    if (!firstName.value.trim()) {
        errors.push('First name is required');
        isValid = false;
    } else if (firstName.value.length < 2 || firstName.value.length > 50) {
        errors.push('First name must be between 2 and 50 characters');
        isValid = false;
    }

    const lastName = form.querySelector('[name="LastName"]');
    if (!lastName.value.trim()) {
        errors.push('Last name is required');
        isValid = false;
    } else if (lastName.value.length < 2 || lastName.value.length > 50) {
        errors.push('Last name must be between 2 and 50 characters');
        isValid = false;
    }

    const email = form.querySelector('[name="Email"]');
    if (!email.value.trim()) {
        errors.push('Email is required');
        isValid = false;
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.value)) {
        errors.push('Please enter a valid email address');
        isValid = false;
    }

    const phone = form.querySelector('[name="Phone"]');
    if (!phone.value.trim()) {
        errors.push('Phone number is required');
        isValid = false;
    } else if (!/^[\d\s-+()]+$/.test(phone.value)) {
        errors.push('Please enter a valid phone number');
        isValid = false;
    }

    const jobTitle = form.querySelector('[name="JobTitle"]');
    if (!jobTitle.value.trim()) {
        errors.push('Job title is required');
        isValid = false;
    } else if (jobTitle.value.length > 100) {
        errors.push('Job title cannot exceed 100 characters');
        isValid = false;
    }

    const imageFile = form.querySelector('input[type="file"]');
    if (imageFile && imageFile.files.length > 0) {
        const file = imageFile.files[0];
        const validTypes = ['image/jpeg', 'image/png', 'image/gif'];
        const maxSize = 5 * 1024 * 1024; 

        if (!validTypes.includes(file.type)) {
            errors.push('Profile image must be a JPEG, PNG, or GIF file');
            isValid = false;
        }
        if (file.size > maxSize) {
            errors.push('Profile image must be less than 5MB');
            isValid = false;
        }
    }

    const errorContainer = document.getElementById('formErrors');
    if (errorContainer) {
        errorContainer.innerHTML = '';
        if (errors.length > 0) {
            const errorList = document.createElement('ul');
            errors.forEach(error => {
                const li = document.createElement('li');
                li.textContent = error;
                errorList.appendChild(li);
            });
            errorContainer.appendChild(errorList);
        }
    }

    return isValid;
}
function validateAuthForm() {
    const form = document.getElementById('authForm');
    if (!form) return false;

    let isValid = true;
    const errors = [];

    const email = form.querySelector('[name="Email"]');
    if (!email.value.trim()) {
        errors.push('Email is required');
        isValid = false;
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.value)) {
        errors.push('Please enter a valid email address');
        isValid = false;
    }

    const password = form.querySelector('[name="Password"]');
    if (!password.value.trim()) {
        errors.push('Password is required');
        isValid = false;
    } else if (password.value.length < 6) {
        errors.push('Password must be at least 6 characters long');
        isValid = false;
    }

    const errorContainer = document.getElementById('formErrors');
    if (errorContainer) {
        errorContainer.innerHTML = '';
        if (errors.length > 0) {
            const errorList = document.createElement('ul');
            errors.forEach(error => {
                const li = document.createElement('li');
                li.textContent = error;
                errorList.appendChild(li);
            });
            errorContainer.appendChild(errorList);
        }
    }

    return isValid;
}

function validateSignupForm() {
    const form = document.getElementById('signupForm');
    if (!form) return false;

    let isValid = true;
    const errors = [];

    const firstName = form.querySelector('[name="FirstName"]');
    if (!firstName.value.trim()) {
        errors.push('First name is required');
        isValid = false;
    } else if (firstName.value.length < 2 || firstName.value.length > 50) {
        errors.push('First name must be between 2 and 50 characters');
        isValid = false;
    }

    const lastName = form.querySelector('[name="LastName"]');
    if (!lastName.value.trim()) {
        errors.push('Last name is required');
        isValid = false;
    } else if (lastName.value.length < 2 || lastName.value.length > 50) {
        errors.push('Last name must be between 2 and 50 characters');
        isValid = false;
    }

    const email = form.querySelector('[name="Email"]');
    if (!email.value.trim()) {
        errors.push('Email is required');
        isValid = false;
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.value)) {
        errors.push('Please enter a valid email address');
        isValid = false;
    }

    const password = form.querySelector('[name="Password"]');
    if (!password.value.trim()) {
        errors.push('Password is required');
        isValid = false;
    } else if (password.value.length < 6) {
        errors.push('Password must be at least 6 characters long');
        isValid = false;
    }

    const confirmPassword = form.querySelector('[name="ConfirmPassword"]');
    if (!confirmPassword.value.trim()) {
        errors.push('Please confirm your password');
        isValid = false;
    } else if (password.value !== confirmPassword.value) {
        errors.push('Passwords do not match');
        isValid = false;
    }

    const errorContainer = document.getElementById('formErrors');
    if (errorContainer) {
        errorContainer.innerHTML = '';
        if (errors.length > 0) {
            const errorList = document.createElement('ul');
            errors.forEach(error => {
                const li = document.createElement('li');
                li.textContent = error;
                errorList.appendChild(li);
            });
            errorContainer.appendChild(errorList);
        }
    }

    return isValid;
}

function validateAdminLoginForm() {
    const form = document.getElementById('adminLoginForm');
    if (!form) return false;

    let isValid = true;
    const errors = [];

    const email = form.querySelector('[name="Email"]');
    if (!email.value.trim()) {
        errors.push('Email is required');
        isValid = false;
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.value)) {
        errors.push('Please enter a valid email address');
        isValid = false;
    }

    const password = form.querySelector('[name="Password"]');
    if (!password.value.trim()) {
        errors.push('Password is required');
        isValid = false;
    } else if (password.value.length < 6) {
        errors.push('Password must be at least 6 characters long');
        isValid = false;
    }

    const errorContainer = document.getElementById('formErrors');
    if (errorContainer) {
        errorContainer.innerHTML = '';
        if (errors.length > 0) {
            const errorList = document.createElement('ul');
            errors.forEach(error => {
                const li = document.createElement('li');
                li.textContent = error;
                errorList.appendChild(li);
            });
            errorContainer.appendChild(errorList);
        }
    }

    return isValid;
}

document.addEventListener('DOMContentLoaded', function() {
    const projectForm = document.getElementById('projectForm');
    if (projectForm) {
        projectForm.addEventListener('submit', function(e) {
            if (!validateProjectForm()) {
                e.preventDefault();
            }
        });
    }

    const memberForm = document.getElementById('memberForm');
    if (memberForm) {
        memberForm.addEventListener('submit', function(e) {
            if (!validateMemberForm()) {
                e.preventDefault();
            }
        });
    }

    const authForm = document.getElementById('authForm');
    if (authForm) {
        authForm.addEventListener('submit', function(e) {
            if (!validateAuthForm()) {
                e.preventDefault();
            }
        });
    }

    const signupForm = document.getElementById('signupForm');
    if (signupForm) {
        signupForm.addEventListener('submit', function(e) {
            if (!validateSignupForm()) {
                e.preventDefault();
            }
        });
    }

    const adminLoginForm = document.getElementById('adminLoginForm');
    if (adminLoginForm) {
        adminLoginForm.addEventListener('submit', function(e) {
            if (!validateAdminLoginForm()) {
                e.preventDefault();
            }
        });
    }
}); 