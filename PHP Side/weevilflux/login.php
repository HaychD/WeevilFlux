<?php
error_reporting(0);
require_once '../hax.php';
require_once 'json.php';

$jsonInput = file_get_contents("php://input");

if($jsonInput != null && $jsonInput != "") {
    if(IsJson($jsonInput)) {
        $jsonInput = json_decode($jsonInput);
        $username = $jsonInput->weevilName;
        $password = $jsonInput->weevilPassword;

        if(!empty($username)) {
            $weevil = new hax($username, $password);
            if($weevil->BotLogin()) {
                $weevil->GetDateJoined($username);
                echo json_encode(["responseCode" => 1, "message" => "Success", "weevilData" => ["userIdx" => $weevil->GrabIdx(), "userTycoon" => $weevil->GrabTycoon(), "userDef" => $weevil->GrabDef(), "loginKey" => $weevil->GrabKey(), "userCookies" => $weevil->GrabCookies()]]);
            }
            else echo json_encode(["responseCode" => -1, "message" => "Weevil credentials are either incorrect, or account is banned."]);
        }
        else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
    }
    else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
}
else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
?>