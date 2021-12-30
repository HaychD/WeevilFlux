<?php
error_reporting(0);
require_once '../../hax.php';
require_once '../../sock.php';
require_once '../../websocket_client.php';
require_once '../json.php';

$jsonInput = file_get_contents("php://input");

if($jsonInput != null && $jsonInput != "") {
    if(IsJson($jsonInput)) {
        $jsonInput = json_decode($jsonInput);
        $username = $jsonInput->weevilName;
        $password = $jsonInput->weevilPassword;
        $idx = $jsonInput->weevilIdx;
        $loginkey = $jsonInput->loginKey;

        if(!empty($username) && !empty($password) && !empty($idx) && !empty($loginkey)) {
            
        }
        else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
    }
    else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
}
else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);

?>