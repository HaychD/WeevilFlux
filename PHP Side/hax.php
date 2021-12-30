<?php

require_once 'location.php';
require_once 'hashlib.php';
require_once 'json.php';

class hax {

    private $Salt = "Wr79mk1PXFac!#%";
    private $Rand = "@O->T1gd";
    private $cookieFile = "cookies.txt";
    private $cookieList = array();
    private $locations = array(); // not really needed

    // user info
    private $weevil_name = "";
    private $weevil_pass = "";
    private $weevil_key = "";
    private $weevil_nonce = "";
    private $weevil_idx = 0;
    private $weevil_tycoon = 0;
    private $weevil_def = "";

    public function __construct($user, $pass) {
        $this->weevil_name = $user;
        $this->weevil_pass = $pass;
    }

    public function BotLogin() {
        $ch = curl_init("https://www.binweevils.com/login");
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        curl_setopt($ch, CURLOPT_POST, true);
        curl_setopt($ch, CURLOPT_POSTFIELDS, "userID=" . $this->weevil_name . "&password=" . $this->weevil_pass);
        curl_setopt($ch, CURLOPT_HEADER, true);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'Connection: keep-alive',
            'User-Agent: 1337JjsHd' . rand(),
            'Content-Type: application/x-www-form-urlencoded'
        ]);
        //curl_setopt($ch, CURLOPT_COOKIEJAR, $this->cookieFile);
        //curl_setopt($ch, CURLOPT_COOKIEFILE, $this->cookieFile);

        $result = curl_exec($ch);
        curl_close($ch);

        preg_match_all('/^Set-Cookie:\s*([^;]*)/mi', $result, $matches);        // get cookie
        foreach($matches[1] as $item) {
            parse_str($item, $cookie);
            $this->cookieList = array_merge($this->cookieList, $cookie);
        }

        if(strpos($result, "register.php") !== false)
        return false;
        else if($this->GetLogKey() && $this->GetNonce())
        return true;
        else return false;
    }

    private function GetLogKey() {
        $ch = curl_init("https://lb.binweevils.com/php2/weevil/get-login-details.php");
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        curl_setopt($ch, CURLOPT_POST, true);
        curl_setopt($ch, CURLOPT_POSTFIELDS, "");
        curl_setopt($ch, CURLOPT_HEADER, true);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'Connection: keep-alive',
            'User-Agent: 1337JjsHd' . rand(),
            'Content-Type: application/x-www-form-urlencoded'
        ]);
        curl_setopt($ch, CURLOPT_COOKIE, $this->GrabCookies());
        //curl_setopt($ch, CURLOPT_COOKIEJAR, $this->cookieFile);
        //curl_setopt($ch, CURLOPT_COOKIEFILE, $this->cookieFile);

        $result = curl_exec($ch);
        curl_close($ch);

        if(strpos($result, "res=1&") !== false) {
            $hasher = new hashlib(explode('loginKey=', $result)[1] . $this->Rand . $this->Salt);
            $this->weevil_key = explode('loginKey=', $result)[1] . $this->Rand . $hasher->Hexdigest();
            $this->weevil_idx = intval(explode('&', explode('userIDX=', $result)[1])[0]);
            $this->weevil_tycoon = intval(explode('&', explode('tycoon=', $result)[1])[0]);
            return true;
        }
        else return false;
    }

    private function GetNonce() {
        $ch = curl_init("https://lb.binweevils.com/weevil/nonce");
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        //curl_setopt($ch, CURLOPT_POST, true);
        //curl_setopt($ch, CURLOPT_POSTFIELDS, "");
        //curl_setopt($ch, CURLOPT_HEADER, true);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'Connection: keep-alive',
            'User-Agent: 1337JjsHd' . rand(),
            'Content-Type: application/x-www-form-urlencoded'
        ]);
        curl_setopt($ch, CURLOPT_COOKIE, $this->GrabCookies());
        //curl_setopt($ch, CURLOPT_COOKIEJAR, $this->cookieFile);
        //curl_setopt($ch, CURLOPT_COOKIEFILE, $this->cookieFile);

        $result = curl_exec($ch);
        curl_close($ch);

        if(strpos($result, "nonce") !== false) { // found nonce
            $this->weevil_nonce = json_decode($result)->nonce;
            return true;
        }
        else return false;
    }

    public function GetDateJoined($weevilname) {
        $ch = curl_init("https://lb.binweevils.com/php2/weevil/getData.php");
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        curl_setopt($ch, CURLOPT_POST, true);
        curl_setopt($ch, CURLOPT_POSTFIELDS, "id=$weevilname&hash=" . md5($weevilname . "61129") . "&timer=61129");
        //curl_setopt($ch, CURLOPT_HEADER, true);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'Connection: keep-alive',
            'User-Agent: 1337JjsHd' . rand(),
            'Content-Type: application/x-www-form-urlencoded'
        ]);
        curl_setopt($ch, CURLOPT_COOKIE, $this->GrabCookies());
        //curl_setopt($ch, CURLOPT_COOKIEJAR, $this->cookieFile);
        //curl_setopt($ch, CURLOPT_COOKIEFILE, $this->cookieFile);

        $result = curl_exec($ch);
        curl_close($ch);

        $this->weevil_def = json_decode($result)->weevil->weevilDef;
        return $result;
    }

    public function GetNestState($weevilname) {
        $ch = curl_init("https://lb.binweevils.com/nest/get-nest-state");
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        curl_setopt($ch, CURLOPT_POST, true);
        curl_setopt($ch, CURLOPT_POSTFIELDS, "id=$weevilname");
        //curl_setopt($ch, CURLOPT_HEADER, true);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'Connection: keep-alive',
            'User-Agent: 1337JjsHd' . rand(),
            'Content-Type: application/x-www-form-urlencoded'
        ]);
        curl_setopt($ch, CURLOPT_COOKIE, $this->GrabCookies());
        //curl_setopt($ch, CURLOPT_COOKIEJAR, $this->cookieFile);
        //curl_setopt($ch, CURLOPT_COOKIEFILE, $this->cookieFile);

        $result = curl_exec($ch);
        curl_close($ch);

        return $result;
    }

    public function GetNestConfig($weevilname) {
        $st = rand(100000, 999999);
        $ch = curl_init("https://lb.binweevils.com/nest/getconfig");
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        curl_setopt($ch, CURLOPT_POST, true);
        curl_setopt($ch, CURLOPT_POSTFIELDS, "id=$weevilname&hash=" . md5("P07aJK8soogA815CxjkTcA==$weevilname$st") . "&st=$st");
        //curl_setopt($ch, CURLOPT_HEADER, true);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'Connection: keep-alive',
            'User-Agent: 1337JjsHd' . rand(),
            'Content-Type: application/x-www-form-urlencoded'
        ]);
        curl_setopt($ch, CURLOPT_COOKIE, $this->GrabCookies());
        //curl_setopt($ch, CURLOPT_COOKIEJAR, $this->cookieFile);
        //curl_setopt($ch, CURLOPT_COOKIEFILE, $this->cookieFile);

        $result = curl_exec($ch);
        curl_close($ch);

        return $result;
    }

    public function KickUser($url) {
        $ch = curl_init($url);
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        //curl_setopt($ch, CURLOPT_POST, true);
        //curl_setopt($ch, CURLOPT_POSTFIELDS, "");
        curl_setopt($ch, CURLOPT_HEADER, true);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'Connection: keep-alive',
            'User-Agent: Mozilla/5.0 (Windows NT 6.3; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/83.0.4103.116 Safari/537.36',
            'Upgrade-Insecure-Requests: 1',
            'cp-extension-installed: Yes',
            'Host: ' . (!!strpos($url, "sfs1") ? "sfs1.binweevils.com" : "sfs2.binweevils.com")
        ]);
        curl_setopt($ch, CURLOPT_COOKIEJAR, $this->cookieFile);
        curl_setopt($ch, CURLOPT_COOKIEFILE, $this->cookieFile);

        $result = curl_exec($ch);
        curl_close($ch);
    }

    public function WarnUser($url) {
        $ch = curl_init($url);
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        //curl_setopt($ch, CURLOPT_POST, true);
        //curl_setopt($ch, CURLOPT_POSTFIELDS, "");
        curl_setopt($ch, CURLOPT_HEADER, true);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'Connection: keep-alive',
            'User-Agent: Mozilla/5.0 (Windows NT 6.3; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/83.0.4103.116 Safari/537.36',
            'Upgrade-Insecure-Requests: 1',
            'cp-extension-installed: Yes',
            'Host: ' . (!!strpos($url, "sfs1") ? "sfs1.binweevils.com" : "sfs2.binweevils.com")
        ]);
        curl_setopt($ch, CURLOPT_COOKIEJAR, $this->cookieFile);
        curl_setopt($ch, CURLOPT_COOKIEFILE, $this->cookieFile);

        $result = curl_exec($ch);
        curl_close($ch);
    }

    public function SilenceUser($url) {
        $ch = curl_init($url);
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        //curl_setopt($ch, CURLOPT_POST, true);
        //curl_setopt($ch, CURLOPT_POSTFIELDS, "");
        curl_setopt($ch, CURLOPT_HEADER, true);
        curl_setopt($ch, CURLOPT_HTTPHEADER, [
            'Connection: keep-alive',
            'User-Agent: Mozilla/5.0 (Windows NT 6.3; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/83.0.4103.116 Safari/537.36',
            'Upgrade-Insecure-Requests: 1',
            'cp-extension-installed: Yes',
            'Host: ' . (!!strpos($url, "sfs1") ? "sfs1.binweevils.com" : "sfs2.binweevils.com")
        ]);
        curl_setopt($ch, CURLOPT_COOKIEJAR, $this->cookieFile);
        curl_setopt($ch, CURLOPT_COOKIEFILE, $this->cookieFile);

        $result = curl_exec($ch);
        curl_close($ch);
    }

    public function GrabUser() {
        return $this->weevil_name;
    }

    public function GrabPass() {
        return $this->weevil_pass;
    }

    public function GrabKey() {
        return $this->weevil_key;
    }

    public function GrabNonce() {
        return $this->weevil_nonce;
    }

    public function GrabIdx() {
        return $this->weevil_idx;
    }

    public function GrabTycoon() {
        return $this->weevil_tycoon;
    }

    public function GrabDef() {
        return $this->weevil_def;
    }

    public function GrabCookieList() {
        return $this->cookieList;
    }

    public function GrabCookies() {
        $cookies = "";
        foreach($this->cookieList as $key => $value) {
            $cookies .= $key.'='.$value.'; ';
        }
        return $cookies;
    }

}

?>