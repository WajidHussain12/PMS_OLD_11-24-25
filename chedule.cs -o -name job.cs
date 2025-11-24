[35mDataRepository/CallPickupRepository.cs[m[36m:[m,[1;31mpickup_type_id[m=@ptypeID,route_code=@routeCode,courier_id=@leopID,CourierName=@leopName,Address=@address,shipment_category_id=@sCategory,pieces=@pcs,weight= @wht,req_city_id=@reqCity
[35mDataRepository/CallPickupRepository.cs[m[36m:[m                    @ptypeID = model.[1;31mpickup_type_id[m,
[35mDataRepository/CallPickupRepository.cs[m[36m:[m                              ( CP_Cell,CP_Name,CP_Email,LandMark,ClientId,ClientName,PickupDate,[1;31mpickup_type_id[m,route_code,courier_id,CourierName,address,shipment_category_id,pieces,weight,req_city_id,pick_city_id,
[35mDataRepository/CallPickupRepository.cs[m[36m:[m                        @ptypeID = model.[1;31mpickup_type_id[m,
[35mDataRepository/CallPickupRepository.cs[m[36m:[mINNER JOIN `pms_ref_pickuptype` pt ON pt.`id` =p.`[1;31mpickup_type_id[m`
[35mDataRepository/ShufflingRepo.cs[m[36m:[mINNER JOIN `pms_ref_pickuptype` pt ON pt.`id` =p.`[1;31mpickup_type_id[m`
[35mDataRepository/ShufflingRepo.cs[m[36m:[m                    query += $" AND p.[1;31mpickup_type_id[m = {pTypeID} ";
[35mDataRepository/ShufflingRepo.cs[m[36m:[m                    query += $" AND a.[1;31mpickup_type_id[m = {pTypeID} ";
[35mModels/CallPickupModel.cs[m[36m:[m        public int [1;31mpickup_type_id[m { get; set; }
[35mWebApplication1/Controllers/Apis/ServiceController.cs[m[36m:[m        //            message = cpmodel.[1;31mpickup_type_id[m == 1 ? $"{cpmodel.ClientId} - {cpmodel.ClientName}" : $"{cpmodel.CP_Name}", //(Cash Pickup / Contact Person name -Area Name)
[35mWebApplication1/Controllers/Apis/ServiceController.cs[m[36m:[m                        message = cpmodel.[1;31mpickup_type_id[m == 1 ? $"{cpmodel.ClientId} - {cpmodel.ClientName}" : $"{cpmodel.CP_Name}",
[35mWebApplication1/Controllers/OnCallController.cs[m[36m:[m        //                message= cpmodel.[1;31mpickup_type_id[m ==1? $"{cpmodel.ClientId} - {cpmodel.ClientName}": $"{cpmodel.CP_Name}", //(Cash Pickup / Contact Person name -Area Name)
[35mWebApplication1/Controllers/OnCallController.cs[m[36m:[m                        message = cpmodel.[1;31mpickup_type_id[m == 1 ? $"{cpmodel.ClientId} - {cpmodel.ClientName}" : $"{cpmodel.CP_Name}",
[35mWebApplication1/Controllers/ShufflingController.cs[m[36m:[m        //            message = cpmodel.[1;31mpickup_type_id[m == 1 ? $"{cpmodel.ClientId} - {cpmodel.ClientName}" : $"{cpmodel.CP_Name}", //(Cash Pickup / Contact Person name -Area Name)
[35mWebApplication1/Controllers/ShufflingController.cs[m[36m:[m                        message = cpmodel.[1;31mpickup_type_id[m == 1 ? $"{cpmodel.ClientId} - {cpmodel.ClientName}" : $"{cpmodel.CP_Name}",
[35mWebApplication1/Views/OnCall/CallPickupList.cshtml[m[36m:[m                @Html.DropDownListFor(x => Model.[1;31mpickup_type_id[m, new SelectList(Model.PickupTypeList, "id", "name"), new { @id = "ddlPickupType", @Class = "form-control", @style = "width:100%" })
[35mWebApplication1/Views/OnCall/Index.cshtml[m[36m:[m                    [1;31mpickup_type_id[m: ScreenId,
[35mWebApplication1/Views/Shuffling/Index.cshtml[m[36m:[m                                    @Html.DropDownListFor(x => Model.[1;31mpickup_type_id[m,
