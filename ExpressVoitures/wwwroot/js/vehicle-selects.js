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
                        $("#SelectedModelID").append('<option value=""> /!\\ Erreur de chargement !</option>')
                        $("#SelectedModelID").prop("disabled", true);                    
                        $("#SelectedTrimID").empty();
                        $("#SelectedTrimID").prop("disabled", true);                    
                    }
                }
            )
        })

        //Gestion du changement de modèle
        $("#SelectedModelID").on("change", function () {
            let modelId = $(this).val();
            $.ajax(
                {
                    url: '/Trim/GETTrimsByModelID',
                    type: 'GET',
                    dataType: 'json',
                    data: { modelID: modelId },
                    success: (trims) => {
                        $("#SelectedTrimID").empty();
                        $("#SelectedTrimID").append('<option value="0">Sélectionnez une finition</option>')
                        $("#SelectedTrimID").prop("disabled", false);      
                        trims.forEach(m => $("#SelectedTrimID").append(`<option value="${m.trimID}"> ${m.trimName}</option>`));
                    },
                    error: () => {
                        $("#SelectedTrimID").empty();
                        $("#SelectedTrimID").append('<option value=""> /!\\ Erreur de chargement !</option>')
                        $("#SelectedTrimID").prop("disabled", true);                      
                    }
                }
            )
        })

    }    
);

window.addEventListener("load", function () {

    //Activation/Désactivation du select gérant les modèles selon selection de la marque
    if ($("#SelectedBrandID").val() != "")
        $("#SelectedModelID").prop("disabled", false);
    else
        $("#SelectedModelID").prop("disabled", true);

    //Activation/Désactivation du select gérant les finitions selon selection du modèle
    if ($("#SelectedModelID").val() != "")
        $("#SelectedTrimID").prop("disabled", false);
    else
        $("#SelectedTrimID").prop("disabled", true);
})
