function ConvertToSelect2(data, text, value, attribute) {
    
    var cdata = $.map(data, function (obj) {
        var newObj = {};
        newObj.id = obj[value];
        newObj.text = obj[text];
        if (attribute != undefined) {
            newObj[attribute] = obj[attribute];
        }

        return newObj;
    });

    return cdata;
}

function DisplaySuccessPopup(message) {
    swal({
        title: "Success",
        text: message,
        icon: "success",
        confirmButtonColor: '#3085d6',
        confirmButtonText: 'OK !',
        confirmButtonClass: 'btn btn-success'
    }).then((value) => {
        window.location.reload();
    });
}

function DisplayErrorPopup(message) {
    swal({
        icon: 'error',
        title: "Error",
        text: message,
        confirmButtonText: 'OK !',
        confirmButtonClass: 'btn btn-danger'
    }).then((value) => {
       // window.location.reload();
    });
}

function GetParameterValues(param) {
    var url = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    for (var i = 0; i < url.length; i++) {
        var urlparam = url[i].split('=');
        if (urlparam[0] == param) {
            return urlparam[1];
        }
    }
}