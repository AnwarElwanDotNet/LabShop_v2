  function previewImage(input) {
    if (input.files && input.files[0]) {
      var reader = new FileReader();
      reader.onload = function (e) {
        var img = document.getElementById("imgPreview");
        img.src = e.target.result;
        img.style.display = "block";
      };
      reader.readAsDataURL(input.files[0]);
    }
  }