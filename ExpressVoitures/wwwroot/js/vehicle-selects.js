$(
    function () {
        //Gestion du changement de marque
        $("#SelectedBrandID").on("change", function () {
            let brandId = $(this).val();
            $.ajax(
                {
                    url: '/Model/GETModelsByBrandID',
                    type: 'GET',
                    dataType: 'json',
                    data: { brandID: brandId },
                    success: (models) => {
                        $("#SelectedModelID").empty();
                        $("#SelectedModelID").append('<option value="0">Sélectionnez un modèle</option>')
                        $("#SelectedModelID").prop("disabled", false);
                        models.forEach(m => $("#SelectedModelID").append(`<option value="${m.modelID}"> ${m.modelName}</option>`));
                        $("#SelectedTrimID").empty();
                        $("#SelectedTrimID").prop("disabled", true);
                    },
                    error: () => {                        
                        $("#SelectedModelID").empty();
                        $("#SelectedModelID").append('<option value="0"> /!\\ Erreur de chargement !</option>')
                        $("#SelectedModelID").prop("disabled", true);                    
                        $("#SelectedTrimID").empty();
                        $("#SelectedTrimID").prop("disabled", true);                    
                    }
                }
            )
        })

      
    }
);
