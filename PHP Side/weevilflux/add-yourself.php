<?php
// NOTICE, THIS SCRIPT IS OUT OF DATE DUE TO THE EDITS OF THE WEBSOCKET CLIENT. EDIT TO OWN OCCORD
error_reporting(0);
require_once '../hax.php';
require_once '../sock.php';
require_once '../websocket_client.php';
require_once 'json.php';

$jsonInput = file_get_contents("php://input");

if($jsonInput != null && $jsonInput != "") {
    if(IsJson($jsonInput)) {
        $jsonInput = json_decode($jsonInput);
        $weevilname = $jsonInput->weevilName;
        $weevilpassword = $jsonInput->weevilPassword;
        $loginkey = $jsonInput->loginKey;
        $cookies = $jsonInput->userCookies;

        if(!empty($weevilname) && !empty($weevilpassword) && !empty($loginkey) && !empty($cookies)) {
            $socks = new sock("sfs2.binweevils.com", 9339);
            if($socks->ConnectToSocket()) {
                if($socks->LoginToBinWeevils("Dirt", $weevilname, $loginkey)) {
                    $res = $socks->SendBuddyRequest($weevilname);
                    if(strpos($res, $weevilname) !== false) {
                        // buddy request should've sent to themself, now accept via websocket
                        $sp = websocket_open("bw-socket-02.binweevils.com", 80, ["Cookie: " . $cookies], $errstr, 10, true, false);
                        if($sp) {
                            websocket_read($sp, $errstr); // just to get initiated response
                            $bytes_written = websocket_write($sp, "friends/get-weevil{\"username\":\"$weevilname\"}");
                            if($bytes_written) {
                                $weevilResponse = websocket_read($sp, $errstr);
                                if(IsJson($weevilResponse)) {
                                    $weevilResponse = json_decode($weevilResponse);
                                    if($weevilResponse->httpCode == 200 && $weevilResponse->responseCode == 1) {
                                        $bytes_written = websocket_write($sp, "friends/handle-request{\"buddy_idx\":\"" . $weevilResponse->weevil->idx . "\", \"status\":\"1\"}");
                                        if($bytes_written) {
                                            $friendResponse = websocket_read($sp, $errstr);
                                            if(IsJson($friendResponse)) {
                                                $friendResponse = json_decode($friendResponse);
                                                if($friendResponse->httpCode == 200 && $friendResponse->responseCode == 1) {
                                                    websocket_close($sp);
                                                    $socks->CloseSocket();
                                                    $weevil = new hax($weevilname, $weevilpassword);
                                                    if($weevil->BotLogin())
                                                    echo json_encode(["responseCode" => 1, "message" => "Success", "weevilData" => ["userIdx" => $weevil->GrabIdx(), "userTycoon" => $weevil->GrabTycoon(), "loginKey" => $weevil->GrabKey(), "userCookies" => $weevil->GrabCookies()]]);
                                                    else echo json_encode(["responseCode" => 2, "message" => "Success"]);
                                                }
                                                else echo json_encode(["responseCode" => -1, "message" => "There was a problem with adding yourself to your buddy list."]);
                                            }
                                            else echo json_encode(["responseCode" => 999, "message" => "Received invalid response from BinWeevils websocket servers."]);
                                        }
                                        else echo json_encode(["responseCode" => -1, "message" => "Unable to write to BinWeevils websocket servers."]);
                                    }
                                    else echo json_encode(["responseCode" => 999, "message" => "Received bad response from BinWeevils websocket servers."]);
                                }
                                else echo json_encode(["responseCode" => 999, "message" => "Received invalid response from BinWeevils websocket servers."]);
                            }
                            else echo json_encode(["responseCode" => -1, "message" => "Unable to write to BinWeevils websocket servers."]);
                        }
                        else echo json_encode(["responseCode" => -1, "message" => "Unable to connect to BinWeevils websocket servers."]);
                    }
                    else echo json_encode(["responseCode" => -1, "message" => "Unable to send buddy request to yourself. | $res"]);
                }
                else echo json_encode(["responseCode" => -1, "message" => "Unable to login to BinWeevils via socket servers."]);
            }
            else echo json_encode(["responseCode" => 999, "message" => "Unable to connect to BinWeevils socket servers."]);
        }
        else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
    }
    else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
}
else echo json_encode(["responseCode" => 999, "message" => "Invalid request data was sent."]);
?>