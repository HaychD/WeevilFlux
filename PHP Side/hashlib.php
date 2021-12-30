<?php
error_reporting(0);

class hashlib {

    private $value;

    public function __construct($val) {
        $this->value = $val;
    }

    public function Hexdigest() {
        return $this->Splice(hash("sha256", $this->value, false), 8);
    }

    private function Splice($source, $count) {
        return substr($source, 0, strlen($source) - $count);
    }

}


?>