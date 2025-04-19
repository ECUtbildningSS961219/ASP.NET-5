let allMembers = [];

let connection = null;
let currentChatReceiverId = null;
let currentChatReceiverName = null;

let addProjectQuill = null;

function openAddMemberModal() {
    document.getElementById('addMemberModal').style.display = 'flex';
    
    const form = document.querySelector('#addMemberModal form');
    if (form) form.reset();
    
    const preview = document.getElementById('profileImagePreview');
    if (preview) preview.src = '/images/default-avatar.png';
}

function closeAddMemberModal() {
    document.getElementById('addMemberModal').style.display = 'none';
}

function formatDate(date) {
    const months = [
        'January', 'February', 'March', 'April', 'May', 'June',
        'July', 'August', 'September', 'October', 'November', 'December'
    ];
    
    const d = new Date(date);
    return `${months[d.getMonth()]} ${d.getDate()}, ${d.getFullYear()}`;
}

function parseFormattedDate(dateStr) {
    const date = new Date(dateStr);
    return date.toISOString().split('T')[0];
}

function openAddProjectModal() {
    document.getElementById("addProjectModal").style.display = "flex";
    
    const today = new Date();
    const thirtyDaysFromNow = new Date();
    thirtyDaysFromNow.setDate(today.getDate() + 30);
    
    const startDateDisplay = document.getElementById('startDateDisplay');
    const endDateDisplay = document.getElementById('endDateDisplay');
    const startDateHidden = document.getElementById('startDateHidden');
    const endDateHidden = document.getElementById('endDateHidden');
    
    if (startDateDisplay && startDateHidden) {
        startDateDisplay.value = formatDate(today);
        startDateHidden.value = today.toISOString().split('T')[0];
    }
    
    if (endDateDisplay && endDateHidden) {
        endDateDisplay.value = formatDate(thirtyDaysFromNow);
        endDateHidden.value = thirtyDaysFromNow.toISOString().split('T')[0];
    }
    
    const quillContainer = document.getElementById('addProjectDescriptionEditor');
    const toolbarContainer = document.getElementById('addProjectToolbar');
    
    if (quillContainer) {
        const quill = new Quill(quillContainer, {
            theme: 'snow',
            placeholder: 'Type something...',
            modules: {
                toolbar: toolbarContainer
            }
        });

        document.querySelector('#addProjectModal form').addEventListener('submit', function() {
            const descriptionInput = document.getElementById('addProjectDescription');
            if (descriptionInput) {
                descriptionInput.value = quill.root.innerHTML;
            }
        });
    }
    
    initializeDatePicker();
}

function initializeDatePicker() {
    const startDateDisplay = document.getElementById('startDateDisplay');
    const endDateDisplay = document.getElementById('endDateDisplay');
    const startDateHidden = document.getElementById('startDateHidden');
    const endDateHidden = document.getElementById('endDateHidden');
    
    if (startDateDisplay && endDateDisplay) {
        flatpickr(startDateDisplay, {
            dateFormat: "F j, Y",
            onChange: function(selectedDates) {
                if (selectedDates[0]) {
                    startDateHidden.value = selectedDates[0].toISOString().split('T')[0];
                    endDatePicker.set('minDate', selectedDates[0]);
                }
            }
        });
        
        const endDatePicker = flatpickr(endDateDisplay, {
            dateFormat: "F j, Y",
            minDate: startDateDisplay.value ? new Date(startDateDisplay.value) : 'today',
            onChange: function(selectedDates) {
                if (selectedDates[0]) {
                    endDateHidden.value = selectedDates[0].toISOString().split('T')[0];
                }
            }
        });
    }
}

function closeAddProjectModal() {
    document.getElementById("addProjectModal").style.display = "none";
    if (addProjectQuill) {
        addProjectQuill.root.innerHTML = '';
    }
}

function closeEditMemberModal() {
    document.getElementById("editMemberModal").style.display = "none";
}

function showNotification(message, type = 'success') {
    const notification = document.createElement('div');
    notification.className = `notification ${type}`;
    notification.textContent = message;
    document.body.appendChild(notification);

    setTimeout(() => {
        notification.style.animation = 'slideOut 0.3s ease forwards';
        setTimeout(() => {
            notification.remove();
        }, 300);
    }, 3000);
}

function openModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.style.display = 'block';
    }
}

function closeModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.style.display = 'none';
    }
}

window.addEventListener('click', function(event) {
    if (event.target.classList.contains('modal')) {
        event.target.style.display = 'none';
    }
});

document.addEventListener('keydown', function(event) {
    if (event.key === 'Escape') {
        const modals = document.getElementsByClassName('modal');
        for (let modal of modals) {
            if (modal.style.display === 'block') {
                modal.style.display = 'none';
            }
        }
    }
});

document.addEventListener('DOMContentLoaded', function() {
    populateDays();
    populateMonths();
    populateYears();
    initializeDarkMode();
    const profileWrapper = document.getElementById('profileWrapper');
    const profileDropdown = document.querySelector('.profile-dropdown-container');

    if (profileWrapper && profileDropdown) {
        profileWrapper.addEventListener('click', function(e) {
            e.stopPropagation();
            profileDropdown.classList.toggle('show');
        });

        document.addEventListener('click', function(e) {
            if (!profileWrapper.contains(e.target) && !profileDropdown.contains(e.target)) {
                profileDropdown.classList.remove('show');
            }
        });
    }
});

function populateDays() {
    const daySelect = document.getElementById('dob-day');
    if (!daySelect) return;
    daySelect.innerHTML = '<option value="">Day</option>';
    for (let i = 1; i <= 31; i++) {
        const option = document.createElement('option');
        option.value = i;
        option.textContent = i;
        daySelect.appendChild(option);
    }
}

function populateMonths() {
    const monthSelect = document.getElementById('dob-month');
    if (!monthSelect) return;
    const months = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    monthSelect.innerHTML = '<option value="">Month</option>';
    months.forEach((month, index) => {
        const option = document.createElement('option');
        option.value = index + 1;
        option.textContent = month;
        monthSelect.appendChild(option);
    });
}

function populateYears() {
    const yearSelect = document.getElementById('dob-year');
    if (!yearSelect) return;
    const currentYear = new Date().getFullYear();
    yearSelect.innerHTML = '<option value="">Year</option>';
    for (let i = currentYear; i >= currentYear - 100; i--) {
        const option = document.createElement('option');
        option.value = i;
        option.textContent = i;
        yearSelect.appendChild(option);
    }
}

document.getElementById('file-upload')?.addEventListener('change', function (event) {
    const [file] = event.target.files;
    if (file) {
        const preview = document.querySelector('.camera-bg');
        preview.style.backgroundImage = `url(${URL.createObjectURL(file)})`;
        preview.style.backgroundSize = 'cover';
        preview.style.backgroundPosition = 'center';
    }
});

document.addEventListener('change', function (e) {
    if (e.target.id === 'edit-file-upload') {
        const [file] = e.target.files;
        if (file) {
            const preview = document.querySelector('#editMemberModal .camera-bg');
            preview.style.backgroundImage = `url(${URL.createObjectURL(file)})`;
            preview.style.backgroundSize = 'cover';
            preview.style.backgroundPosition = 'center';
        }
    }
});

function toggleDropdown(memberId) {
    const dropdown = document.getElementById(`dropdown-${memberId}`);
    dropdown.style.display = dropdown.style.display === "none" ? "block" : "none";
}

document.addEventListener('click', function (e) {
    if (!e.target.closest('.member-card')) {
        document.querySelectorAll('.dropdown-wrapper').forEach(el => el.style.display = 'none');
    }
});

function openEditMemberModal(memberId) {
    fetch(`/Admin/GetMemberForEdit?id=${memberId}`)
        .then(response => response.text())
        .then(html => {
            document.getElementById('editMemberModalContainer').innerHTML = html;
            document.getElementById('editMemberModal').style.display = 'flex';
            
            const fileInput = document.getElementById('edit-file-upload');
            if (fileInput) {
                fileInput.addEventListener('change', function(event) {
                    const [file] = event.target.files;
                    if (file) {
                        const preview = document.getElementById('profileImagePreview');
                        preview.src = URL.createObjectURL(file);
                    }
                });
            }
        });
}

function deleteMember(memberId) {
    if (confirm("Are you sure you want to delete this member?")) {
        fetch(`/Admin/DeleteMember/${memberId}`, { method: 'POST' })
            .then(response => {
                if (response.ok) {
                    window.location.reload();
                } else {
                    alert("Failed to delete the member.");
                }
            });
    }
}

function updateNotificationCount(count) {
    const badge = document.getElementById('notificationCount');
    if (badge) {
        badge.textContent = count;
        badge.style.display = count > 0 ? 'inline-block' : 'none';
    }
}

function toggleNotifications() {
    const dropdown = document.getElementById('notificationDropdown');
    if (!dropdown) return;

    const isVisible = dropdown.style.display === 'block';
    dropdown.style.display = isVisible ? 'none' : 'block';

    if (!isVisible) {
        fetch('/Admin/GetNotifications')
            .then(response => response.text())
            .then(html => {
                dropdown.innerHTML = html;
            });

        fetch('/Admin/ClearNotifications', {
            method: 'POST'
        }).then(response => {
            if (response.ok) {
                updateNotificationCount(0);
            } else {
                console.error("Failed to clear notifications");
            }
        });
    }
}

document.addEventListener('DOMContentLoaded', function () {
    const icon = document.getElementById("notificationIcon");
    const dropdown = document.getElementById("notificationDropdown");

    if (icon && dropdown) {
        icon.addEventListener('click', function (e) {
            e.stopPropagation();
            toggleNotifications();
        });

        document.addEventListener('click', function (e) {
            if (!dropdown.contains(e.target) && e.target !== icon) {
                dropdown.style.display = 'none';
            }
        });
    }
});

function toggleSettingsDropdown() {
    const container = document.getElementById('settingsDropdownContainer');
    container.classList.toggle('show');
}

function initializeDarkMode() {
    const darkModeToggle = document.getElementById('darkModeToggle');
    const prefersDarkScheme = window.matchMedia('(prefers-color-scheme: dark)');
    
    const savedTheme = localStorage.getItem('theme');
    if (savedTheme === 'dark' || (!savedTheme && prefersDarkScheme.matches)) {
        document.documentElement.classList.add('dark');
        if (darkModeToggle) darkModeToggle.checked = true;
    }

    prefersDarkScheme.addEventListener('change', (e) => {
        if (!localStorage.getItem('theme')) {
            if (e.matches) {
                document.documentElement.classList.add('dark');
                if (darkModeToggle) darkModeToggle.checked = true;
            } else {
                document.documentElement.classList.remove('dark');
                if (darkModeToggle) darkModeToggle.checked = false;
            }
        }
    });

    if (darkModeToggle) {
        darkModeToggle.addEventListener('change', function() {
            if (this.checked) {
            document.documentElement.classList.add('dark');
            localStorage.setItem('theme', 'dark');
        } else {
            document.documentElement.classList.remove('dark');
            localStorage.setItem('theme', 'light');
        }
    });
    }
}

document.addEventListener('click', function (e) {
    const wrapper = document.getElementById('settingsWrapper');
    const dropdown = document.getElementById('settingsDropdownContainer');

    if (!wrapper.contains(e.target)) {
        dropdown.classList.remove('show');
    }
});

    document.addEventListener("DOMContentLoaded", function () {
        const tabs = document.querySelectorAll(".tab-button");
    const cards = document.querySelectorAll(".project-card");

        tabs.forEach(tab => {
        tab.addEventListener("click", () => {
            tabs.forEach(t => t.classList.remove("active"));
            tab.classList.add("active");

            const filter = tab.dataset.filter;

            cards.forEach(card => {
                const status = card.dataset.status;
                if (filter === "all") {
                    card.style.display = "block";
                } else if (filter === "started" && status === "started") {
                    card.style.display = "block";
                } else if (filter === "completed" && status === "completed") {
                    card.style.display = "block";
                } else {
                    card.style.display = "none";
                }
            });
        });
        });
    });

function initializeProjectImageUpload() {
    const projectIconPreview = document.querySelector('.project-icon-preview');
    const projectImageUpload = document.querySelector('.project-image-upload');

    if (projectIconPreview && projectImageUpload) {
        projectIconPreview.addEventListener('click', () => {
            projectImageUpload.click();
        });

        projectImageUpload.addEventListener('change', (e) => {
            const file = e.target.files[0];
            if (file) {
                const reader = new FileReader();
                reader.onload = (e) => {
                    const img = projectIconPreview.querySelector('img');
                    if (img) {
                        img.src = e.target.result;
                    } else {
                        const newImg = document.createElement('img');
                        newImg.src = e.target.result;
                        projectIconPreview.innerHTML = '';
                        projectIconPreview.appendChild(newImg);
                    }
                };
                reader.readAsDataURL(file);
            }
        });
    }
}

function initializeEditProjectMemberSelection(modal) {
    const memberInputWrapper = modal.querySelector('.edit-member-input-wrapper');
    if (!memberInputWrapper) return;

    const selectedMembers = memberInputWrapper.querySelector('.edit-selected-members');
    const searchInput = memberInputWrapper.querySelector('.edit-member-search-input');
    const suggestions = memberInputWrapper.querySelector('.edit-member-suggestions');
    
    const selectedMemberIds = new Set();
    
    function createMemberToken(member) {
        const token = document.createElement('div');
        token.className = 'member-token';
        token.innerHTML = `
            <img src="${member.profileImage || '/images/default-avatar.png'}" alt="${member.firstName} ${member.lastName}" class="token-avatar">
            <span class="token-text">${member.firstName} ${member.lastName}</span>
            <button type="button" class="remove-btn" aria-label="Remove member">
                <i class="fas fa-times"></i>
            </button>
            <input type="hidden" name="AddProject.TeamMemberIds[]" value="${member.id}" />
        `;
        
        const removeBtn = token.querySelector('.remove-btn');
        removeBtn.addEventListener('click', () => {
            token.remove();
            selectedMemberIds.delete(member.id);
        });
        
        return token;
    }
    
    let debounceTimeout;
    searchInput.addEventListener('input', () => {
        clearTimeout(debounceTimeout);
        debounceTimeout = setTimeout(async () => {
            const query = searchInput.value.trim();
            if (query.length < 2) {
                suggestions.style.display = 'none';
                return;
            }
            
            try {
                const response = await fetch(`/Admin/SearchMembers?query=${encodeURIComponent(query)}`);
                if (!response.ok) throw new Error('Failed to fetch members');
                
                const members = await response.json();
                const filteredMembers = members.filter(m => !selectedMemberIds.has(m.id));
                
                if (filteredMembers.length === 0) {
                    suggestions.style.display = 'none';
                    return;
                }
                
                suggestions.innerHTML = filteredMembers.map(member => `
                    <div class="suggestion-item" data-member-id="${member.id}">
                        <img src="${member.profileImage || '/images/default-avatar.png'}" alt="${member.firstName} ${member.lastName}" class="suggestion-avatar">
                        <div class="suggestion-info">
                            <div class="suggestion-name">${member.firstName} ${member.lastName}</div>
                            <div class="suggestion-email">${member.email}</div>
                        </div>
                    </div>
                `).join('');
                
                suggestions.style.display = 'block';
            } catch (error) {
                console.error('Error fetching members:', error);
            }
        }, 300);
    });
    
    suggestions.addEventListener('click', (e) => {
        const suggestionItem = e.target.closest('.suggestion-item');
        if (!suggestionItem) return;
        
        const memberId = suggestionItem.dataset.memberId;
        const memberName = suggestionItem.querySelector('.suggestion-name').textContent;
        const memberAvatar = suggestionItem.querySelector('.suggestion-avatar').src;
        const memberEmail = suggestionItem.querySelector('.suggestion-email').textContent;
        
        if (!selectedMemberIds.has(memberId)) {
            const [firstName, lastName] = memberName.split(' ');
            const member = { 
                id: memberId, 
                firstName, 
                lastName,
                profileImage: memberAvatar,
                email: memberEmail 
            };
            const token = createMemberToken(member);
            selectedMembers.appendChild(token);
            selectedMemberIds.add(memberId);
        }
        
        searchInput.value = '';
        suggestions.style.display = 'none';
    });
    
    document.addEventListener('click', (e) => {
        if (!memberInputWrapper.contains(e.target)) {
            suggestions.style.display = 'none';
        }
    });

    const existingMemberInputs = modal.querySelectorAll('input[name="AddProject.TeamMemberIds[]"]');
    existingMemberInputs.forEach(input => {
        const memberId = input.value;
        selectedMemberIds.add(memberId);
    });
}

function openEditProjectModal(id) {
    console.log('Opening edit modal for project ID:', id);
    fetch(`/Admin/GetProjectForEdit?id=${id}`)
        .then(response => response.text())
        .then(html => {
            document.getElementById('editProjectModalContainer').innerHTML = html;
            
            const modal = document.getElementById('editProjectModal');
            modal.style.display = 'flex';
            
            initializeProjectImageUpload();
            
            const quillContainer = document.querySelector('#editProjectDescriptionEditor');
            if (quillContainer) {
                const quill = new Quill(quillContainer, {
                    theme: 'snow',
                    modules: {
                        toolbar: '#editProjectToolbar'
                    }
                });
                
                const descriptionInput = document.getElementById('editProjectDescription');
                if (descriptionInput && descriptionInput.value) {
                    quill.root.innerHTML = descriptionInput.value;
                }
                
                document.querySelector('#editProjectModal form').addEventListener('submit', function() {
                    document.getElementById('editProjectDescription').value = quill.root.innerHTML;
                });
            }

            const editStartDateDisplay = document.getElementById('editStartDateDisplay');
            const editStartDateHidden = document.getElementById('editStartDateHidden');
            const editEndDateDisplay = document.getElementById('editEndDateDisplay');
            const editEndDateHidden = document.getElementById('editEndDateHidden');

            if (editStartDateHidden.value) {
                const startDate = new Date(editStartDateHidden.value);
                editStartDateDisplay.value = formatDate(startDate);
            }
            if (editEndDateHidden.value) {
                const endDate = new Date(editEndDateHidden.value);
                editEndDateDisplay.value = formatDate(endDate);
            }

            flatpickr(editStartDateDisplay, {
                dateFormat: "F j, Y",
                defaultDate: editStartDateHidden.value,
                onChange: function(selectedDates) {
                    editStartDateHidden.value = selectedDates[0].toISOString().split('T')[0];
                }
            });

            flatpickr(editEndDateDisplay, {
                dateFormat: "F j, Y",
                defaultDate: editEndDateHidden.value,
                minDate: editStartDateHidden.value,
                onChange: function(selectedDates) {
                    editEndDateHidden.value = selectedDates[0].toISOString().split('T')[0];
                }
            });

            initializeEditProjectMemberSelection(modal);
        });
}

function closeEditProjectModal() {
    const modal = document.getElementById('editProjectModal');
    modal.style.display = 'none';
}

function toggleProjectDropdown(id, event) {
    event.stopPropagation();
    const dropdown = document.getElementById(`projectDropdown-${id}`);
    const allDropdowns = document.getElementsByClassName('dropdown-wrapper');
    
    for (let d of allDropdowns) {
        if (d !== dropdown) {
            d.style.display = 'none';
        }
    }
    
    if (dropdown.style.display === 'none') {
        dropdown.style.display = 'block';
    } else {
        dropdown.style.display = 'none';
    }
}

document.addEventListener('click', function (event) {
    if (!event.target.matches('.dropdown-toggle')) {
        const dropdowns = document.getElementsByClassName('dropdown-content');
        for (let dropdown of dropdowns) {
            if (dropdown.classList.contains('show')) {
                dropdown.classList.remove('show');
            }
        }
    }
});

function deleteProject(id) {
    if (confirm('Are you sure you want to delete this project?')) {
        fetch(`/Admin/DeleteProject/${id}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            }
        })
        .then(response => {
            if (response.ok) {
                window.location.reload();
            } else {
                alert('Failed to delete project. Please try again.');
            }
        })
        .catch(error => {
            console.error('Error:', error);
            alert('An error occurred while deleting the project.');
        });
    }
}

function openTeamMemberSelector(projectId) {
    fetch(`/Admin/TeamMemberSelector?projectId=${projectId}`)
        .then(response => response.text())
        .then(html => {
            const existingModal = document.getElementById('teamMemberSelectorModal');
            if (existingModal) {
                existingModal.remove();
            }

            document.body.insertAdjacentHTML('beforeend', html);

            document.getElementById('teamMemberSelectorModal').style.display = 'flex';
            
            const dropdowns = document.querySelectorAll('.dropdown-wrapper');
            dropdowns.forEach(dropdown => dropdown.style.display = 'none');
        });
}

function closeTeamMemberSelector() {
    const modal = document.getElementById('teamMemberSelectorModal');
    if (modal) {
        modal.style.display = 'none';
        modal.remove();
    }
}

function selectTeamMember(memberId, projectId) {
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    
    fetch(`/Admin/AddProjectMember?projectId=${projectId}&memberId=${memberId}`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': token
        }
    })
    .then(response => {
        if (response.ok) {
            closeTeamMemberSelector();
            showNotification('Team member added successfully', 'success');
            window.location.reload();
        } else {
            response.text().then(error => {
                console.error('Error:', error);
                showNotification('Failed to add team member: ' + error, 'error');
            });
        }
    })
    .catch(error => {
        console.error('Error:', error);
        showNotification('An error occurred while adding the team member', 'error');
    });
}

function togglePassword(fieldId) {
    const input = document.getElementById(fieldId);
    if (!input) return;
    
    const button = input.nextElementSibling;
    if (!button) return;
    
    const icon = button.querySelector('i');
    if (!icon) return;
    
    if (input.type === 'password') {
        input.type = 'text';
        icon.classList.remove('fa-eye');
        icon.classList.add('fa-eye-slash');
    } else {
        input.type = 'password';
        icon.classList.remove('fa-eye-slash');
        icon.classList.add('fa-eye');
    }
}

function initializeEditMemberFileUpload() {
    const fileInput = document.getElementById('edit-file-upload');
    if (fileInput) {
        fileInput.addEventListener('change', function(event) {
            const [file] = event.target.files;
            if (file) {
                const preview = document.getElementById('profileImagePreview');
                if (preview) {
                    preview.src = URL.createObjectURL(file);
                }
            }
        });
    }
}

function initializeMemberSelection(modal) {
    const memberInputWrapper = document.querySelector('.member-input-wrapper');
    if (!memberInputWrapper) return;

    const selectedMembers = document.createElement('div');
    selectedMembers.className = 'selected-members';
    
    const memberInputGroup = document.createElement('div');
    memberInputGroup.className = 'member-input-group';
    
    const searchInput = document.createElement('input');
    searchInput.type = 'text';
    searchInput.className = 'member-search-input';
    searchInput.placeholder = 'Search members...';
    
    memberInputGroup.appendChild(searchInput);
    selectedMembers.appendChild(memberInputGroup);
    memberInputWrapper.appendChild(selectedMembers);
    
    const suggestions = document.createElement('div');
    suggestions.className = 'member-suggestions';
    suggestions.style.display = 'none';
    memberInputWrapper.appendChild(suggestions);
    
    const selectedMemberIds = new Set();
    
    function createMemberToken(member) {
        const token = document.createElement('div');
        token.className = 'member-token';
        token.innerHTML = `
            <img src="${member.profileImage || '/images/default-avatar.png'}" alt="${member.firstName} ${member.lastName}" class="token-avatar">
            <span class="token-text">${member.firstName} ${member.lastName}</span>
            <button type="button" class="remove-btn" aria-label="Remove member">
                <i class="fas fa-times"></i>
            </button>
            <input type="hidden" name="AddProject.TeamMemberIds[]" value="${member.id}" />
        `;
        
        const removeBtn = token.querySelector('.remove-btn');
        removeBtn.addEventListener('click', () => {
            token.remove();
            selectedMemberIds.delete(member.id);
        });
        
        return token;
    }
    
    let debounceTimeout;
    searchInput.addEventListener('input', () => {
        clearTimeout(debounceTimeout);
        debounceTimeout = setTimeout(async () => {
            const query = searchInput.value.trim();
            if (query.length < 2) {
                suggestions.style.display = 'none';
                return;
            }
            
            try {
                const response = await fetch(`/Admin/SearchMembers?query=${encodeURIComponent(query)}`);
                if (!response.ok) throw new Error('Failed to fetch members');
                
                const members = await response.json();
                const filteredMembers = members.filter(m => !selectedMemberIds.has(m.id));
                
                if (filteredMembers.length === 0) {
                    suggestions.style.display = 'none';
                    return;
                }
                
                suggestions.innerHTML = filteredMembers.map(member => `
                    <div class="suggestion-item" data-member-id="${member.id}">
                        <img src="${member.profileImage || '/images/default-avatar.png'}" alt="${member.firstName} ${member.lastName}" class="suggestion-avatar">
                        <div class="suggestion-info">
                            <div class="suggestion-name">${member.firstName} ${member.lastName}</div>
                            <div class="suggestion-email">${member.email}</div>
                        </div>
                    </div>
                `).join('');
                
                suggestions.style.display = 'block';
            } catch (error) {
                console.error('Error fetching members:', error);
            }
        }, 300);
    });
    
    suggestions.addEventListener('click', (e) => {
        const suggestionItem = e.target.closest('.suggestion-item');
        if (!suggestionItem) return;
        
        const memberId = suggestionItem.dataset.memberId;
        const memberName = suggestionItem.querySelector('.suggestion-name').textContent;
        const memberAvatar = suggestionItem.querySelector('.suggestion-avatar').src;
        const memberEmail = suggestionItem.querySelector('.suggestion-email').textContent;
        
        if (!selectedMemberIds.has(memberId)) {
            const [firstName, lastName] = memberName.split(' ');
            const member = { 
                id: memberId, 
                firstName, 
                lastName,
                profileImage: memberAvatar,
                email: memberEmail 
            };
            const token = createMemberToken(member);
            memberInputGroup.before(token);
            selectedMemberIds.add(memberId);
        }
        
        searchInput.value = '';
        suggestions.style.display = 'none';
    });
    
    document.addEventListener('click', (e) => {
        if (!memberInputWrapper.contains(e.target)) {
            suggestions.style.display = 'none';
        }
    });
}

let searchTimeout;
const searchInput = document.querySelector('.search-wrapper input');
const searchResults = document.createElement('div');
searchResults.className = 'search-results';
document.querySelector('.search-wrapper').appendChild(searchResults);

searchInput?.addEventListener('input', function(e) {
    const query = e.target.value.trim();
    
    clearTimeout(searchTimeout);
    
    if (query.length < 2) {
        searchResults.style.display = 'none';
        return;
    }
    
    searchTimeout = setTimeout(async () => {
        try {
            console.log('Searching for:', query);
            const [projectsResponse, membersResponse] = await Promise.all([
                fetch(`/Admin/SearchProjects?query=${encodeURIComponent(query)}`),
                fetch(`/Admin/SearchMembers?query=${encodeURIComponent(query)}`)
            ]);
            
            if (!projectsResponse.ok || !membersResponse.ok) {
                throw new Error('Search request failed');
            }
            
            const [projects, members] = await Promise.all([
                projectsResponse.json(),
                membersResponse.json()
            ]);
            
            console.log('Projects response:', projects);
            console.log('Members response:', members);
            
            displaySearchResults(projects, members);
        } catch (error) {
            console.error('Search error:', error);
            searchResults.innerHTML = '<div class="search-error">An error occurred while searching</div>';
            searchResults.style.display = 'block';
        }
    }, 300);
});

function displaySearchResults(projects, members) {
    console.log('Displaying search results:', { projects, members });
    
    const projectsList = projects?.success ? projects.projects : [];
    const membersList = Array.isArray(members) ? members : [];
    
    if (!projectsList.length && !membersList.length) {
        searchResults.innerHTML = '<div class="search-no-results">No results found</div>';
        searchResults.style.display = 'block';
        return;
    }
    
    let html = '';
    
    if (projectsList.length) {
        html += '<div class="search-section"><h3>Projects</h3>';
        projectsList.forEach(project => {
            html += `
                <div class="search-result-item" onclick="navigateToProjects('${project.id}')">
                    <div class="search-result-image">
                        <img src="${project.image || '/images/default-project-icon.svg'}" alt="${project.name}" />
                    </div>
                    <div class="search-result-content">
                        <h4 class="search-result-title">${project.name}</h4>
                        <p class="search-result-description">${project.description || 'No Description'}</p>
                        <div class="search-result-meta">${project.client || 'No Client'}</div>
                    </div>
                </div>
            `;
        });
        html += '</div>';
    }
    
    if (membersList.length) {
        html += '<div class="search-section"><h3>Team Members</h3>';
        membersList.forEach(member => {
            html += `
                <div class="search-result-item" onclick="navigateToMembers('${member.id}')">
                    <div class="search-result-image">
                        <img src="${member.profileImage || '/images/avatar-male.svg'}" alt="${member.firstName} ${member.lastName}" />
                    </div>
                    <div class="search-result-content">
                        <h4 class="search-result-title">${member.firstName} ${member.lastName}</h4>
                        <p class="search-result-description">${member.jobTitle || ''}</p>
                        <div class="search-result-meta">${member.email}</div>
                    </div>
                </div>
            `;
        });
        html += '</div>';
    }
    
    searchResults.innerHTML = html;
    searchResults.style.display = 'block';
}

function navigateToProjects(projectId) {
    window.location.href = `/Admin/Projects?highlight=${projectId}`;
}

function navigateToMembers(memberId) {
    window.location.href = `/Admin/Members?highlight=${memberId}`;
}

document.addEventListener('DOMContentLoaded', function() {
    const urlParams = new URLSearchParams(window.location.search);
    const highlightId = urlParams.get('highlight');
    
    if (highlightId) {
        const projectCard = document.querySelector(`.project-card[data-id="${highlightId}"]`);
        const memberCard = document.querySelector(`.member-card[data-id="${highlightId}"]`);
        
        if (projectCard) {
            highlightCard(projectCard);
        } else if (memberCard) {
            highlightCard(memberCard);
        }
    }
});

function highlightCard(card) {
    card.classList.add('highlight');
    card.scrollIntoView({ behavior: 'smooth', block: 'center' });
    setTimeout(() => {
        card.classList.remove('highlight');
    }, 3000);
}

document.addEventListener('click', function(e) {
    if (!e.target.closest('.search-wrapper')) {
        searchResults.style.display = 'none';
    }
});

async function initializeSignalRConnection() {
    try {
        connection = new signalR.HubConnectionBuilder()
            .withUrl("/chatHub")
            .withAutomaticReconnect()
            .build();

        connection.on("ReceiveMessage", (senderId, message) => {
            appendMessage(message, false);
        });

        connection.on("ReceiveNotification", (notification) => {
            showNotification(notification.message, 'info');
            updateNotificationCount(parseInt(document.getElementById('notificationCount')?.textContent || '0') + 1);

            const dropdown = document.getElementById('notificationDropdown');
            if (dropdown) {
                fetch('/Admin/GetNotifications')
                    .then(response => response.text())
                    .then(html => {
                        dropdown.innerHTML = html;
                    });
            }
        });

        await connection.start();
        console.log("SignalR Connected.");
        
        const userId = document.querySelector('meta[name="user-id"]')?.content;
        if (userId) {
            await connection.invoke("JoinChat", userId);
        }
    } catch (err) {
        console.error(err);
        setTimeout(initializeSignalRConnection, 5000);
    }
}

function openChatModal(receiverId, receiverName) {
    currentChatReceiverId = receiverId;
    currentChatReceiverName = receiverName;
    
    const modal = document.getElementById('chatModal');
    const receiverNameElement = document.getElementById('chatReceiverName');
    const messagesList = document.getElementById('messagesList');
    
    receiverNameElement.textContent = receiverName;
    messagesList.innerHTML = '';
    modal.style.display = 'flex';
    
    document.getElementById('messageInput').focus();
}

function closeChatModal() {
    const modal = document.getElementById('chatModal');
    modal.style.display = 'none';
    currentChatReceiverId = null;
    currentChatReceiverName = null;
}

async function sendMessage() {
    if (!connection || !currentChatReceiverId) return;
    
    const messageInput = document.getElementById('messageInput');
    const message = messageInput.value.trim();
    
    if (!message) return;
    
    try {
        const userId = document.querySelector('meta[name="user-id"]')?.content;
        if (!userId) {
            console.error('User ID not found');
            return;
        }

        await connection.invoke("SendMessage", userId, currentChatReceiverId, message);
        
        messageInput.value = '';

        appendMessage(message, true);
    } catch (err) {
        console.error('Error sending message:', err);
    }
}

function appendMessage(message, isSent) {
    const messagesList = document.getElementById('messagesList');
    const messageElement = document.createElement('div');
    messageElement.className = `message ${isSent ? 'sent' : 'received'}`;
    
    const time = new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    
    messageElement.innerHTML = `
        ${message}
        <div class="message-time">${time}</div>
    `;
    
    messagesList.appendChild(messageElement);
    messagesList.scrollTop = messagesList.scrollHeight;
}

document.addEventListener('DOMContentLoaded', function() {
    initializeSignalRConnection();
    
    document.getElementById('messageInput')?.addEventListener('keypress', function(e) {
        if (e.key === 'Enter') {
            sendMessage();
        }
    });
});

function initializeTermsPopup() {
    const termsLink = document.getElementById('terms-link');
    const termsPopup = document.querySelector('.terms-popup');
    const termsOverlay = document.querySelector('.terms-popup-overlay');
    const termsClose = document.querySelector('.terms-popup-close');

    if (termsLink && termsPopup && termsOverlay && termsClose) {
        termsLink.addEventListener('click', (e) => {
            e.preventDefault();
            termsPopup.classList.add('show');
            termsOverlay.classList.add('show');
        });

        termsClose.addEventListener('click', () => {
            termsPopup.classList.remove('show');
            termsOverlay.classList.remove('show');
        });

        termsOverlay.addEventListener('click', () => {
            termsPopup.classList.remove('show');
            termsOverlay.classList.remove('show');
        });
    }
}

document.addEventListener('DOMContentLoaded', function() {
    populateDays();
    populateMonths();
    populateYears();
    
    initializeDarkMode();
    
    initializeTermsPopup();
    
    initializeEditMemberFileUpload();
    initializeProjectImageUpload(); 
    
    initializeMemberSelection();
    
    const profileWrapper = document.getElementById('profileWrapper');
    const profileDropdown = document.querySelector('.profile-dropdown-container');

    if (profileWrapper && profileDropdown) {
        profileWrapper.addEventListener('click', function(e) {
            e.stopPropagation();
            toggleProfileDropdown();
        });

        document.addEventListener('click', function(e) {
            if (!profileWrapper.contains(e.target) && !profileDropdown.contains(e.target)) {
                profileDropdown.classList.remove('show');
            }
        });
    }
});

function toggleProfileDropdown() {
    const profileWrapper = document.getElementById('profileWrapper');
    const profileDropdown = document.querySelector('.profile-dropdown-container');
    
    if (profileWrapper && profileDropdown) {
        profileDropdown.classList.toggle('show');
        
        document.addEventListener('click', function closeDropdown(e) {
            if (!profileWrapper.contains(e.target) && !profileDropdown.contains(e.target)) {
                profileDropdown.classList.remove('show');
                document.removeEventListener('click', closeDropdown);
            }
        });
    }
}

document.addEventListener('DOMContentLoaded', () => {
    if (!getCookie("cookieConsent")) {
        showCookieModal();
    }
});

function showCookieModal() {
    const modal = document.getElementById('cookieModal');
    if (modal) modal.style.display = "flex";

    const consentValue = getCookie('cookieConsent');
    if (!consentValue) return;

    try {
        const consent = JSON.parse(consentValue);
        document.getElementById("cookieFunctional").checked = consent.functional;
        document.getElementById("cookieAnalytics").checked = consent.analytics;
        document.getElementById("cookieMarketing").checked = consent.marketing;
    } catch (error) {
        console.error('Unable to handle cookie consent values', error);
    }
}

function hideCookieModal() {
    const modal = document.getElementById("cookieModal");
    if (modal) modal.style.display = "none";
}

function getCookie(name) {
    const nameEQ = name + "=";
    const cookies = document.cookie.split(';');
    for (let cookie of cookies) {
        cookie = cookie.trim();
        if (cookie.indexOf(nameEQ) === 0) {
            return decodeURIComponent(cookie.substring(nameEQ.length));
        }
    }
    return null;
}

async function acceptAll() {
    const consent = {
        essential: true,
        functional: true,
        analytics: true,
        marketing: true
    };

    await handleConsent(consent);
    hideCookieModal();
}

async function acceptSelected() {
    const form = document.getElementById("cookieconsentForm");
    const formData = new FormData(form);

    const consent = {
        essential: true,
        functional: formData.get("functional") === "on",
        analytics: formData.get("analytics") === "on",
        marketing: formData.get("marketing") === "on",
    }
    await handleConsnet(consent)
    hideCookieModal()
}

async function handleConsent(consent) {
    try {
        const res = await fetch('/cookies/setcookies', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(consent)
        });

        if (!res.ok) {
            console.error('Unable to set cookie consent', await res.text());
        }
    } catch (error) {
        console.error("Error:: ", error);
    }
}

document.querySelector('.read-more-link')?.addEventListener('click', function (e) {
    e.preventDefault();
    window.open('/privacy-policy', '_blank');
});

