var ClsSetting = {
    GetAll: function () {
        Helper.AjaxCallGet(
            "https://localhost:7042/api/Setting",
            {},
            "json",
            function (data) {

                $("#LinkFacebook").attr("href", data.faceBookLink);                
                $("#LinkTwitter").attr("href", data.twitterLink);
                $("#LinkInstagram").attr("href", data.instgramLink);
                $("#Description").html(data.websiteDescription);
              
            },
            function () { }
        );
    },
}

$(document).ready(function () {
    ClsSetting.GetAll();
});
