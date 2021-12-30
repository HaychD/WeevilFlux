<?php
error_reporting(0);
require_once '../hax.php';
require_once '../sock.php';
require_once 'json.php';

$jsonInput = file_get_contents("php://input");

if($jsonInput != "" && $jsonInput != null) {
    if(IsJson($jsonInput)) {
        $jsonInput = json_decode($jsonInput);
        $username = $jsonInput->weevilName;
        $password = $jsonInput->weevilPassword;
        $locname = $jsonInput->locationName;
        $locid = $jsonInput->locationID;
        $server = $jsonInput->serverName;

        if(!empty($username) && !empty($password) && !empty($locname) && !empty($locid) && !empty($server)) {
            $hax = new hax($username, $password);
            if($hax->BotLogin()) {
                $socks = new sock((strtolower($server) == "dirt" || strtolower($server) == "slime" ? "sfs2.binweevils.com" : "sfs1.binweevils.com"), 9339);
                if($socks->ConnectToSocket()) {
                    if($socks->LoginToBinWeevils(ucfirst($server), $username, $hax->GrabKey())) {
                        $weevils = $socks->GetUsersInArea($locid . ':' . $locname, $username);
                        $socks->CloseSocket();
                        echo json_encode(["responseCode" => 1, "message" => "Success", "data" => ["userCount" => count($weevils), "weevilNames" => $weevils]]);
                    }
                }
            }
            else echo json_encode(["responseCode" => -1, "message" => "Could not login to bot account."]);
        }
        else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
    }
    else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
}
else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);;
?>