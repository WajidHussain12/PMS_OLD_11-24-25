$(document).ready(function () {
    $('.disablecopypaste').on("cut copy paste", function (e) {
        e.preventDefault();
    });



});
function OnChangeFunction(type, ID, R, allowchar, errormsg) {
    var message = "";

    


    switch (type.toUpperCase()) {
        case "IMAGE":

            var control = document.getElementById($(ID)[0].id);
            if (control.files.length == 0)
                return false;

            var size = control.files[0].size;
            if (R != 0 && size > R) {
                $(ID).val('');
                message = "Size Exceed";
            }

            var type = control.files[0].type;

            if (typeof (allowchar) !== 'undefined' && allowchar != "") {
                var splitAllowChar = allowchar.split(',');
                var allowformat = false;
                for (var i = 0; i < splitAllowChar.length; i++) {
                    if (splitAllowChar[i] == type) {
                        allowformat = true;
                    }
                }
                if (allowformat == false) {
                    $(ID).val('');
                    message = "Format not Supported";
                }
            }
            else {
                $(ID).val('');
            }

            break;

        default:
           
    }
    RemoveErrorClass();
    if (typeof (errormsg) !== 'undefined' && errormsg != "") {

        $("#" + errormsg).html(message).addClass("customerror");
    }
}
function KeypressFunction(type, ID, R, allowchar) {
    


    var V = $(ID).val();
    var e = event || this.event || window.event || e;
    var charCode = e.which || e.keyCode;
    var L = V.length;


    if (typeof (allowchar) !== 'undefined' && allowchar != "") {
        var splitAllowChar = allowchar.split(',');
        var character = String.fromCharCode(e.charCode);
        for (var i = 0; i < splitAllowChar.length; i++) {
            if (splitAllowChar[i].charCodeAt(0) == charCode && (L + 1) < R) {
                return true;
            }
        }
    }

    if (typeof R !== typeof undefined && R == "" && R == null)
        R = 0;

    switch (type.toUpperCase()) {
        case "FILE":

            if (L > 14)
                e.preventDefault();
            else if (L == 5 || L == 13) {
                V = V + "-";
                $(ID).val(V);
            }

            break;
        case "CNIC":

            if (L > 14)
                e.preventDefault();
            else if (L == 5 || L == 13) {
                V = V + "-";
                $(ID).val(V);
            }

            break;
        case "NTN":

            if (L > 10)
                e.preventDefault();
            else if (L == 7) {
                V = V + "-";
                $(ID).val(V);
            }

            break;
        case "MOBILE":
            if (charCode == 31 && charCode == 45 && (charCode < 48 || charCode > 57) && (L + 1) > R)
                e.preventDefault();
            break;
        case "PHONE":
            if (charCode < 48 || charCode > 57 || (L + 1) > R)
                e.preventDefault();
            break;
        case "NUMBER":
            if (charCode < 48 || charCode > 57 || (L + 1) > R)
                e.preventDefault();
            break;
        case "DECIMALNUMBER":
            if (charCode < 46 || charCode > 57 || charCode == 47 || (L + 1) > R)
                e.preventDefault();
            break;
        case "ALPHABET":
            if ((charCode < 65 || charCode > 90) && (charCode < 97 || charCode > 122) || (L + 1) > R)
                e.preventDefault();
            break;
        case "ALPHANUMERIC":
            if ((charCode < 65 || charCode > 90) && (charCode < 97 || charCode > 122) && (charCode < 46 || charCode > 57) || (L + 1) > R)
                e.preventDefault();
            break;
        case "CODE":
            if ((charCode >= 65 || charCode <= 90) && (charCode >= 97 || charCode <= 122) && (L > 5))
                e.preventDefault();
            break;
        case "DATE":
            var L = V.length;

            if (charCode < 48 || charCode > 57 || L == 10)
                e.preventDefault();
            else if (L == 2 || L == 5) {
                V = V + "/";
                $(ID).val(V);
            }

            break;
        default:

    }
}
function IsEmpty(str, chkzero) {
    var val = str;

    var chkStatus = (typeof (val) === 'undefined' || val == 'NaN' || val == false || val == null || val.length <= 0) ? true : false;

    if (!chkStatus && chkzero == true) {

        val == parseInt(val);
        if (val == 0) {
            return false;
        } else {
            return chkStatus;
        }

    }
    return chkStatus;
}
function CheckImage(ele) {
    var file = ele.files[0];
    var fileType = file["type"];
    var ValidImageTypes = ["image/gif", "image/jpeg", "image/png"];
    if ($.inArray(fileType, ValidImageTypes) < 0) {
        return false;
    }
    return true;
}
function RemoveErrorClass() {
    $(".customerror").removeClass("customerror").html("");
}




function JSONDateConversion(D) {

    if (D != "" && D != null) {
        var setdate = new Date(parseInt(D.replace("/Date(", "").replace(")/", ""), 10));

        if (setdate.getHours() == "0") {
            setdate = setdate.getDate() + "-" + (setdate.getMonth() + 1) + "-" + setdate.getFullYear();
        }
        else {
            setdate = setdate.getDate() + "-" + (setdate.getMonth() + 1) + "-" +
                setdate.getFullYear() + " " + setdate.getHours() + ":" + setdate.getMinutes() + ":" + setdate.getSeconds();
        }

        return setdate;
    }
    else { return null; }
}





function AnimateRotate(angle) {
    // caching the object for performance reasons
    var $elem = $('#MyDiv2');

    // we use a pseudo object for the animation
    // (starts from `0` to `angle`), you can name it as you want
    $({ deg: 0 }).animate({ deg: angle }, {
        duration: 2000,
        step: function (now) {
            // in the step-callback (that is fired each step of the animation),
            // you can use the `now` paramter which contains the current
            // animation-position (`0` up to `angle`)
            $elem.css({
                transform: 'rotate(' + now + 'deg)'
            });
        }
    });
}