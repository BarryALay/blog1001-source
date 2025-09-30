<?php

// see if server is already running
$addr = file_get_contents('addr.json');

if ($addr) {
    $urls = json_decode($addr, true);
    if (isset($urls['ConfigURLS'])) {
        $url = $urls['ConfigURLS'];
        if (str_contains($url, ';')) {
            $url = substr($url, 0, strpos($url,';') - 1);
        }

        $urlParts = explode(":", $url);
        $url = substr($urlParts[1], 2);
        $port = $urlParts[2];

        // check if port is open
        $socket = socket_create(AF_INET, SOCK_STREAM, SOL_TCP);
        $result = socket_connect($socket, $url, $port);
        if (!$result) {
            unset($url);
            unset($port);
        }

        socket_close($socket);
    }
}

// start the server component if necessary
if (!isset($url)) {

    $host = '127.0.0.1';
    $startPort = 0;

    $server = stream_socket_server("tcp://$host:$startPort", $errno, $errstr);
    if ($server) {
        $address = stream_socket_get_name($server, false);
        fclose($server);

        $addrParts = explode(":", $address);
        $url = $addrParts[0];
        $port = $addrParts[1];

        $command = "nohup ./PHPBridge --urls http://$address > /dev/null 2>&1 &";
        exec($command, $output, $return);

        // allow server to start
        sleep(1);
    } else {
        die($errno);
    }
}

$request = "$_SERVER[HTTP_HOST]$_SERVER[REQUEST_URI]";

// forward headers from client
foreach (getallheaders() as $key => $value) {
    $headers[$key] = $value;
}

$ch = curl_init();
curl_setopt($ch, CURLOPT_URL, $url);
curl_setopt($ch, CURLOPT_PORT, $port);
curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);

curl_setopt($ch, CURLOPT_HTTPHEADER, $headers);

$response = curl_exec($ch);

if (curl_errno($ch)) {
    die(curl_error($ch));
}

$httpStatus = curl_getinfo($ch, CURLINFO_HTTP_CODE);
$httpType = curl_getinfo($ch, CURLINFO_CONTENT_TYPE);

curl_close($ch);

header("Content-Type: $httpType");
http_response_code($httpStatus);

echo $response;

?>