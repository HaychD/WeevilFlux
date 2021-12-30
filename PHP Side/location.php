<?php
//error_reporting(0);

function GrabLocs() {
    $opts = [
        "http" => [
            "method" => "GET",
            "header" => "Content-Type: application/x-www-form-urlencoded\r\n" . 
                "Keep-Alive: true\r\n" . 
                "User-Agent: 1337JjsHd"
        ]
    ];

    $context = stream_context_create($opts);
    $result = file_get_contents("https://play.binweevils.net/binConfig/getFile/11/uk/locationDefinitions.xml", false, $context);
    $xml = simplexml_load_string($result) or die("Could not parse xml");
    $names = array();

    foreach($xml->children() as $test) {
        array_push($names, $test["id"].":".$test["name"]);
    }

    return $names;
}


?>