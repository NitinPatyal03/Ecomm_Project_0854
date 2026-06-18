var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {

    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Admin/CoverType/GetAll"
        },
        "columns": [
            { "data": "name", "width": "70%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                        <a href="/Admin/CoverType/Upsert/${data}" class="btn btn-info text-white">
                            <i class="fas fa-edit"></i> Edit
                        </a>
                        <a class="btn btn-danger text-white" onclick='Delete("/Admin/CoverType/Delete/${data}")'>
                            <i class="fas fa-trash-alt"></i> Delete
                        </a>
                    </div>
                    `;
                },
                "width": "30%"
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