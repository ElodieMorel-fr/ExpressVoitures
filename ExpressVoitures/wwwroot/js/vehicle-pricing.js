$(function () {
    //Calcul du prix d'achat        
    function UpdateSalePrice() {
        
        let purchasePrice = $("#PurchasePrice").val();
        let repairCost = $("#RepairCost").val();
        $.ajax(
            {
                url: 'GetSalePrice',
                type: 'GET',
                dataType: 'json',
                data: { purchasePrice: purchasePrice, repairCost: repairCost },
                success: (saleprice) => {                    
                    $("#SalePrice").val(saleprice);                   

                },
                error: () => {
                    $("#SalePrice").val("");                    
                }
            }
        )
    }

    //Gestion du changement de prix d'achat
    $("#PurchasePrice").on("change", UpdateSalePrice);

    //Gestion du changement de coût de réparation
    $("#RepairCost").on("change", UpdateSalePrice);
})