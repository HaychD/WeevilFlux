<?php
error_reporting(0);

require_once 'hax.php';
require_once 'websocket_client.php';
require_once 'json.php';

$jsonInput = file_get_contents("php://input");

if(!empty($jsonInput)) {
    if(IsJson($jsonInput)) {
        $jsonInput = json_decode($jsonInput);
        $weevilname = $jsonInput->weevilName;

        $hax = new hax("theplanter", "binner123");

        if($hax->BotLogin()) {
            $sp = websocket_open("bw-socket-02.binweevils.com", 80, ["Cookie: " . $hax->GrabCookies()], $errstr, 10, true, false);
            if($sp) {
                websocket_read($sp, $errstr);
                $bytes_written = websocket_write($sp, "friends/get-weevil{\"username\":\"$weevilname\"}");
                if($bytes_written) {
                    $response = websocket_read($sp, $errstr);
                    websocket_close($sp);

                    if(IsJson($response)) {
                        $response = json_decode($response);
                        if($response->responseCode == 1 && $response->httpCode == 200) {
                            echo json_encode(["idx" => $response->weevil->idx, "username" => $weevilname, "weevilDef" => $response->weevil->weevilDef, "on" => "0", "level" => $response->weevil->level, "tycoon" => $response->weevil->tycoon, "lastLog" => $response->weevil->lastLog]);
                            return;
                        } else echo 'error';
                    } else echo 'error';
                } else echo 'error';
            }
            else echo 'error';
        }
        else echo 'error';
    }
    else echo 'error';
}
else echo 'error';

?>