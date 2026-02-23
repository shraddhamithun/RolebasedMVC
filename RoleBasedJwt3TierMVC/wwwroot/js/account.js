$("#btnRegister").click(function () {

    var data = {
        FullName: $("#FullName").val(),
        Email: $("#Email").val(),
        Password: $("#Password").val(),
        RoleId: $("#RoleId").val()
    };

    $.post("/Account/Register", data, function (res) {
        if (res.success) {
            alert("Registered Successfully");
            window.location = "/Account/Login";
        } else {
            alert(res.message);
        }
    });
});

$("#btnLogin").click(function () {

    var data = {
        Email: $("#Email").val(),
        Password: $("#Password").val()
    };

    $.post("/Account/Login", data, function (res) {
        if (res.success) {
            if (res.role === "User")
                window.location = "/Home/UserDashboard";
            else if (res.role === "Manager")
                window.location = "/Home/ManagerDashboard";
            else
                window.location = "/Home/HrDashboard";
        } else {
            alert("Invalid Credentials");
        }
    });
});
