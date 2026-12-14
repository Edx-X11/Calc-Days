// EDX Days: the desktop app. The game itself is the website in ../dist, running offline in the system's web view.
#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

fn main() {
    edx_days_lib::run()
}
