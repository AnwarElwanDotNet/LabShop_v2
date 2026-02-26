var Helper =
{
    AjaxCallGet: function (url, parameters, returnFormat, success, failer) {
        $.ajax({
            url: url,
            data: parameters,
            dataType: returnFormat,
            type: "GET",
            success: function (data) {
                if (typeof success === "function") {
                    success(data);
                }
            },
            error: function (xhr, status, error) {
                if (typeof failer === "function") {
                    failer(xhr, status, error);
                } else {
                    var errorMessage = xhr.status + ": " + xhr.statusText;
                    console.log("Error - " + errorMessage);
                }
            }
        });
    }
};
