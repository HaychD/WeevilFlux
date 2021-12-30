<?php
error_reporting(0);

require_once 'hax.php';
require_once 'websocket_client.php';
require_once 'json.php';

$jsonInput = file_get_contents("php://input");

if(!empty($jsonInput)) {
    if(IsJson($jsonInput)) {
        $jsonInput = json_decode($jsonInput);
        $user = $jsonInput->weevilName;
        $pass = $jsonInput->weevilPass;
        $def = $jsonInput->weevilDef;

        $hax = new hax($user, $pass);
        if($hax->BotLogin()) {
            $sp = websocket_open("bw-socket-02.binweevils.com", 80, ["Cookie: " . $hax->GrabCookies()], $errstr, 10, true, false);
            if($sp) {
                websocket_read($sp, $errstr);
                websocket_read($sp, $errstr);

                if(websocket_write($sp, "weevil/change-def" . json_encode(["def" => $def]))) {
                    echo websocket_read($sp, $errstr);
                }
                else
                echo 'error';
            }
            else
            echo 'error';
        }
        else
        echo 'error';
    }
    else
    echo 'error';
}
else
echo 'error';
?>