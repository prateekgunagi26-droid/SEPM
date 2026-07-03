document.getElementById('userForm').addEventListener('submit', function (e) {
    e.preventDefault();
    addUserToTable();
    resetForm(); // Reset the form after submission
});

function addUser() {
    document.getElementById('userModal').style.display = 'block';
}

function closeModal() {
    document.getElementById('userModal').style.display = 'none';
}

function addUserToTable() {
    var table = document.getElementById('userTable').getElementsByTagName('tbody')[0];
    var newRow = table.insertRow();

    var idCell = newRow.insertCell(0);
    var nameCell = newRow.insertCell(1);
    var emailCell = newRow.insertCell(2);
    var usernameCell = newRow.insertCell(3);
    var departmentCell = newRow.insertCell(4);
    var actionsCell = newRow.insertCell(5);

    idCell.innerHTML = table.rows.length;
    nameCell.innerHTML = document.getElementById('name').value;
    emailCell.innerHTML = document.getElementById('email').value;
    usernameCell.innerHTML = document.getElementById('username').value;
    departmentCell.innerHTML = document.getElementById('department').value;
    actionsCell.innerHTML = '<button onclick="deleteUser(this)">Delete</button>';

    closeModal();
}

function deleteUser(button) {
    var row = button.parentNode.parentNode;
    row.parentNode.removeChild(row);
}

function resetForm() {
    document.getElementById('userForm').reset(); // Resets the form fields
}
