#!/bin/bash
. /home/pi/.bashrc

/home/pi/MusicServer.sh &
/home/pi/piserver.sh &

exit 0

