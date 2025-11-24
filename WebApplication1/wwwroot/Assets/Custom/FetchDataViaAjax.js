var getUrl = window.location;
//var baseUrl = getUrl.protocol + "//" + getUrl.host + "/" + getUrl.pathname.split('/')[1];
var baseUrl = getUrl.protocol + "//" + getUrl.host;
function GetData(areaname, controllerName, actionName, param, callback, callbackparameter, dt, async, httpType)
{
    debugger;
    var Url = baseUrl + areaname + controllerName + actionName + '?' + param;

    if (async == undefined) {
        async = true;
    }

    $.ajax({
        type: httpType,
        url: Url,
        dataType: dt,
        async: async,
        beforeSend: function () {
            if (async == true) {
                $(".loader").show();
            }
        },
        complete: function () {
            $(".loader").hide();
        },
        success: function (returnValue)
        {

           
            if (callback != undefined) {
                callback(returnValue, callbackparameter);
            }

        },
        error: function (req, status, error)
        {
          
            // DisplayPopUp(req.responseText, 'error', 'Error');
            swal({
                title: "Error",
                text: req.responseText.substr(52, 185),
                icon: "error"
            });
            return false;
        }
    });
};