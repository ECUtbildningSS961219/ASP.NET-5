$(document).ready(function() {
    async function loadAdministrators() {
        try {
            const response = await fetch('/Admin/GetAdministrators');
            const admins = await response.json();
            
            const adminList = document.getElementById('adminList');
            adminList.innerHTML = '';
            
            if (admins.length === 0) {
                adminList.innerHTML = `
                    <tr>
                        <td colspan="3" class="text-center">No administrators found</td>
                    </tr>
                `;
                return;
            }
            
            admins.forEach(admin => {
                const row = document.createElement('tr');
                row.innerHTML = `
                    <td>${admin.fullName || 'N/A'}</td>
                    <td>${admin.email}</td>
                    <td>${admin.id}</td>
                `;
                adminList.appendChild(row);
            });
        } catch (error) {
            console.error('Error loading administrators:', error);
            const adminList = document.getElementById('adminList');
            adminList.innerHTML = `
                <tr>
                    <td colspan="3" class="text-center error">Error loading administrators</td>
                </tr>
            `;
        }
    }

    function showFormMessage(formId, message, isSuccess) {
        const messageElement = document.getElementById(`${formId}Message`);
        if (messageElement) {
            messageElement.innerHTML = `
                <div class="form-message ${isSuccess ? 'success' : 'error'}">
                    <i class="fas ${isSuccess ? 'fa-check-circle' : 'fa-exclamation-circle'}"></i>
                    ${message}
                </div>
            `;
            messageElement.style.display = 'block';
            
            setTimeout(() => {
                messageElement.style.display = 'none';
            }, 5000);
        }
    }

    function isValidEmail(email) {
        const emailRegex = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;
        return emailRegex.test(email);
    }

    function isValidUUID(uuid) {
        const uuidRegex = /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$/;
        return uuidRegex.test(uuid);
    }

    async function handleFormSubmission(form, endpoint, successMessage, errorMessage) {
        try {
            const formData = new FormData(form);
            const response = await fetch(endpoint, {
                method: 'POST',
                body: formData
            });

            const result = await response.json();
            
            if (response.ok) {
                showFormMessage(form.id, successMessage, true);
                form.reset();
                loadAdministrators();
            } else {
                showFormMessage(form.id, result.message || errorMessage, false);
            }
        } catch (error) {
            showFormMessage(form.id, 'An error occurred. Please try again.', false);
            console.error('Error:', error);
        }
    }

    document.addEventListener('DOMContentLoaded', function() {
        const promoteForm = document.getElementById('promoteForm');
        const demoteForm = document.getElementById('demoteForm');

        if (promoteForm) {
            promoteForm.addEventListener('submit', function(e) {
                e.preventDefault();
                handleFormSubmission(
                    this,
                    '/Admin/PromoteToAdmin',
                    'User promoted to administrator successfully',
                    'Failed to promote user to administrator'
                );
            });
        }

        if (demoteForm) {
            demoteForm.addEventListener('submit', function(e) {
                e.preventDefault();
                handleFormSubmission(
                    this,
                    '/Admin/DemoteFromAdmin',
                    'User demoted from administrator successfully',
                    'Failed to demote user from administrator'
                );
            });
        }

        loadAdministrators();
    });
}); 