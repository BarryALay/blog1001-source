<?php

//
// takes query parameters level1-5
//

// get url from running server
$addr = file_get_contents('addr.json');

if ($addr) {
    $urls = json_decode($addr, true);
    if (isset($urls['ConfigURLS'])) {
        $url = $urls['ConfigURLS'];
        if (str_contains($url, ';')) {
            $url = substr($url, 0, strpos($url, ';') - 1);
        }

        $urlParts = explode(":", $url);
        $url = substr($urlParts[1], 2);
        $port = $urlParts[2];
    }
} else {
    die(500);
}

$path = $url;
if (isset($_GET["level1"])) {
    $path = $path . "/" . $_GET["level1"];
}
if (isset($_GET["level2"])) {
    $path = $path . "/" . $_GET["level2"];
}
if (isset($_GET["level3"])) {
    $path = $path . "/" . $_GET["level3"];
}
if (isset($_GET["level4"])) {
    $path = $path . "/" . $_GET["level4"];
}
if (isset($_GET["level5"])) {
    $path = $path . "/" . $_GET["level5"];
}

$ch = curl_init();
curl_setopt($ch, CURLOPT_URL, $path);
curl_setopt($ch, CURLOPT_PORT, $port);
curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);

// forward headers from client
foreach (getallheaders() as $key => $value) {
    $headers[$key] = $value;
}

curl_setopt($ch, CURLOPT_HTTPHEADER, $headers);

// forward appropriate verb
switch ($_SERVER['REQUEST_METHOD']) {
    case 'POST':
        curl_setopt($ch, CURLOPT_POST, true);
        curl_setopt($ch, CURLOPT_POSTFIELDS, file_get_contents('php://input'));
        break;
    case 'PUT':
        curl_setopt($ch, CURLOPT_CUSTOMREQUEST, 'PUT');
        curl_setopt($ch, CURLOPT_POSTFIELDS, file_get_contents('php://input'));
        break;
    case 'DELETE':
        curl_setopt($ch, CURLOPT_CUSTOMREQUEST, 'DELETE');
        break;
    case 'PATCH':
        curl_setopt($ch, CURLOPT_CUSTOMREQUEST, 'PATCH');
        curl_setopt($ch, CURLOPT_POSTFIELDS, file_get_contents('php://input'));
        break;
}

$response = curl_exec($ch);

if (curl_errno($ch)) {
    $errno = curl_errno($ch);
    $errmsg = curl_error($ch);
    $logger->debug(">> cURL error $errno: $errmsg");
    die(curl_error($ch));
}

$httpStatus = curl_getinfo($ch, CURLINFO_HTTP_CODE);
$httpType = curl_getinfo($ch, CURLINFO_CONTENT_TYPE);

curl_close($ch);

header("Content-Type: $httpType");
http_response_code($httpStatus);

echo $response;

?>