<?php
error_reporting(0);

function IsJson($input) : bool
{
    $input = json_decode($input);
    if($input == "" || $input == null) return false; else return true;
}

?>