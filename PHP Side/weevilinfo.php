<?php
error_reporting(0);
require_once 'hax.php';
require_once 'websocket_client.php';
require_once 'json.php';

$jsonInput = file_get_contents("php://input");

if($jsonInput != null && $jsonInput != "") {
    if(IsJson($jsonInput)) {
        $jsonInput = json_decode($jsonInput);
        $weevilname = $jsonInput->weevilName;
        $hax = new hax("theplanter", "binner123");

        if($hax->BotLogin()) {
            $dJRes = $hax->GetDateJoined($weevilname);
            $nStateRes = $hax->GetNestState($weevilname);
            $nConfigRes = json_encode(simplexml_load_string($hax->GetNestConfig($weevilname))) or die("something went wrong with getting weevil info. please check to see if you are entering the username correctly.");

            if(IsJson($dJRes)) $dJRes = json_decode($dJRes);
            else {
                echo 'something went wrong with getting weevil info. please check to see if you are entering the username correctly.';
                return;
            }

            if(IsJson($nConfigRes)) $nConfigRes = json_decode($nConfigRes);
            else {
                echo 'something went wrong with getting weevil info. please check to see if you are entering the username correctly.';
                return;
            }

            //var_dump($nConfigRes);
            //return;

            $sp = websocket_open("bw-socket-02.binweevils.com", 80, ["Cookie: " . $hax->GrabCookies()], $errstr, 10, true, false);
            if($sp) {
                websocket_read($sp, $errstr);
                $bytes_written = websocket_write($sp, "friends/get-weevil{\"username\":\"$weevilname\"}");
                if($bytes_written) {
                    $response = websocket_read($sp, $errstr);
                    websocket_close($sp);

                    if(IsJson($response)) {
                        $res = json_decode($response);
                        if($res->responseCode == 1 && $res->httpCode == 200) {
                            $dateJoined = new DateTime($dJRes->weevil->dateJoined);
                            $lastUpdatedNest = new DateTime(strval(explode('lastUpdate=', $nStateRes)[1]));
                            $unlockedRoomData = [];
                            $lockedRoomData = [];
                            $unlockedItemData = [];

                            foreach($nConfigRes->loc as $locData) {
                                array_push($unlockedRoomData, ["id" => intval($locData->{"@attributes"}->id), "instanceID" => intval($locData->{"@attributes"}->instanceID),
                                "roomColour" => $locData->{"@attributes"}->colour, "itemData" => [], "totalItemsInRoom" => 0]);
                            }

                            foreach($nConfigRes->lockedLoc as $lockedLocData) {
                                if($lockedLocData->{"@attributes"}->id == "" || $lockedLocData->{"@attributes"}->id == null)
                                array_push($lockedRoomData, ["id" => intval($lockedLocData->id), "instanceID" => intval($lockedLocData->instanceID), "hasItems" => intval($lockedLocData->hasItems)]);
                                else
                                array_push($lockedRoomData, ["id" => intval($lockedLocData->{"@attributes"}->id), "instanceID" => intval($lockedLocData->{"@attributes"}->instanceID), "hasItems" => intval($lockedLocData->{"@attributes"}->hasItems)]);
                            }

                            foreach($nConfigRes->item as $locItemData) {
                                if($locItemData->{"@attributes"}->id == "" || $locItemData->{"@attributes"}->id == null)
                                array_push($unlockedItemData, ["id" => intval($locItemData->id), "cat" => intval($locItemData->cat), "configName" => $locItemData->configName, "fName" => $locItemData->fName, "locID" => intval($locItemData->locID), "pc" => intval($locItemData->pc), "x" => intval($locItemData->x), "z" => intval($locItemData->z), "r" => intval($locItemData->r), "crntPos" => intval($locItemData->crntPos), "fID" => intval($locItemData->fID), "spot" => $locItemData->spot]);
                                else
                                array_push($unlockedItemData, ["id" => intval($locItemData->{"@attributes"}->id), "cat" => intval($locItemData->{"@attributes"}->cat), "configName" => $locItemData->{"@attributes"}->configName, "fName" => $locItemData->{"@attributes"}->fName, "locID" => intval($locItemData->{"@attributes"}->locID), "pc" => intval($locItemData->{"@attributes"}->pc), "x" => intval($locItemData->{"@attributes"}->x), "z" => intval($locItemData->{"@attributes"}->z), "r" => intval($locItemData->{"@attributes"}->r), "crntPos" => intval($locItemData->{"@attributes"}->crntPos), "fID" => intval($locItemData->{"@attributes"}->fID), "spot" => $locItemData->{"@attributes"}->spot]);
                            }

                            foreach($unlockedItemData as $itemData) {
                                foreach($unlockedRoomData as $key => $roomData) {
                                    if($itemData["locID"] == $roomData["instanceID"]) {
                                        array_push($unlockedRoomData[$key]["itemData"], $itemData);
                                        $unlockedRoomData[$key]["totalItemsInRoom"] = count($unlockedRoomData[$key]["itemData"]);
                                    }
                                }
                            }

                            echo json_encode(["responseCode" => 1, "message" => "Success", "data" => ["weevilName" => $weevilname, "userIDX" => $res->weevil->idx, "weevilDef" => $res->weevil->weevilDef, 
                            "userLevel" => $res->weevil->level, "weevilXp" => (explode('&', explode('xp=', $nStateRes)[1])[0] == '' || explode('&', explode('xp=', $nStateRes)[1])[0] == null ? null : intval(explode('&', explode('xp=', $nStateRes)[1])[0])), "userTycoon" => $res->weevil->tycoon, "dateJoined" => $dateJoined->format("M j, Y G:i:s A"), "lastLog" => date("M j, Y G:i:s A", $res->weevil->lastLog),
                            "nestScore" => intval(explode('&', explode('score=', $nStateRes)[1])[0]), "nestFuel" => intval(explode('&', explode('fuel=', $nStateRes)[1])[0]), "lastUpdatedNest" => $lastUpdatedNest->format("M j, Y G:i:s A"),
                            "nestCanSubmit" => intval($nConfigRes->{"@attributes"}->canSubmit), "gardenCanSubmit" => intval($nConfigRes->{"@attributes"}->gardenCanSubmit), "unlockedRoomData" => $unlockedRoomData, "lockedRoomData" => $lockedRoomData, "totalUnlockedRooms" => count($nConfigRes->loc), "totalLockedRooms" => count($nConfigRes->lockedLoc), "totalRoomsAvailable" => (count($nConfigRes->loc) + count($nConfigRes->lockedLoc)), "totalItemsFromUnlockedRooms" => count($nConfigRes->item)]]);
                        }
                        else echo 'something went wrong with getting weevil info. please check to see if you are entering the username correctly.';
                    }
                    else echo 'sorry, could not parse information.';
                }
            }
        }
        else echo 'sorry, but could not gather resources to check weevil information.';
    }
    else echo ':/';
}
else echo ':/';
?>