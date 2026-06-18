var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {

    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Admin/Company/GetAll"
        },
        "columns": [
            { "data": "name", "width": "15%" },
            { "data": "streetAddress", "width": "15%" },
            { "data": "city", "width": "15%" },
            { "data": "state", "width": "15%" },
            {"data": "postalCode","width": "15%"},
            { "data": "phoneNumber", "width": "15%" },
            {
                "data": "isAuthorizedCompany",
                "render": function (data) {
                    if (data) {
                        return `
                    <input type="checkbox" checked disabled/>
                    `;
                    }
                    else {
                        return `
                    <input type="checkbox" disabled/>
                    `;
                    }
                },
                "width": "30%"
            },
            {
                "data": "id",
                "render": function (data) {
                    return `
                <div class="text-center">

                    <a href="/Admin/Company/Upsert/${data}" class="btn btn-info">
                        <i class="fas fa-edit"></i>
                    </a>

                    <a class="btn btn-danger" onclick="Delete('/Admin/Company/Delete/${data}')">
                        <i class="fas fa-trash-alt"></i>
                    </a>

                </div>
            `;
                }
            }
        ],
        "pageLength": 2,
        "lengthMenu": [2, 4, 6, 8, 10]
    });

}

function Delete(url) {
    //alert(url);
    swal({
        title: "Are you sure you want to delete?",
        text: "You will not be able to restore the data!",
        icon: "warning",
        buttons: true,
        dangerModel: true
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        dataTable.ajax.reload();
                    }
                    else {
                        toastr.error(data.message);
                    }
                }
            })
        }
    })
}