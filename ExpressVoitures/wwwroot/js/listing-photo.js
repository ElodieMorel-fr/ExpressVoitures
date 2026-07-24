$(
    function () {                
        $("#PhotoFile").on("change", function (event) {            
            const file = event.target.files[0];
            if (!file) return;            
            
            const reader = new FileReader();
            //FileReader lit le fichier de manière asynchrone (donc pas instantanément).
            //L'évènement load se déclenche lorsque FileReader a fini de lire le fichier
            reader.onload = function (e) {
                $("#photoPreview")
                    .attr("src", e.target.result)
                    .show();
            };            

            reader.readAsDataURL(file);            

        })

    }
);