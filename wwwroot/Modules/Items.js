var ClsItems =
{
    GetAll: function () {
        Helper.AjaxCallGet(
            "https://localhost:7042/api/Items",
            {},
            "json",
            function (data) {

                var htmlData = "";

                for (var i = 0; i < data.data.length; i++) {
                    htmlData += ClsItems.DrawItem(data.data[i]);
                }
                console.log(htmlData);
                var d1 = document.getElementById("ItemArea");
                d1.innerHTML = htmlData; 


                $('#ItemPagination').pagination({
                    dataSource: data.data,
                    pageSize: 20,
                    showGoInput: true,
                    showGoButton: true,
                    callback: function (data, pagination) {
                        var htmlData = "";

                        for (var i = 0; i < data.length; i++) {
                            htmlData += ClsItems.DrawItem(data[i]);
                        }
                     
                        var d1 = document.getElementById("ItemArea");
                        d1.innerHTML = htmlData; 
                      
                    }
                })
            },
            function () { }
        );
    },

    DrawItem: function (item) {
        var data = `
        <div class="col-xl-3 col-6 col-grid-box">
            <div class="product-box">
                <div class="img-wrapper">
                    <div class="front">
                        <a href="#"><img src=""
                        class="img-fluid blur-up lazyload bg-img" alt="" onerror="this.src='/Uploads/Items/placeholder.jpg'"></a>
                    </div>
                    <div class="back">
                        <a href="#"><img src=""
                        class="img-fluid blur-up lazyload bg-img" alt="" onerror="this.src='/Uploads/Items/placeholder.jpg'"></a>
                    </div>
                </div>
                <div class="product-detail">
                    <h6>${item.itemName}</h6>
                    <h4>${item.salesPrice}</h4>
                </div>
            </div>
        </div>`;
        return data;
    }
};
