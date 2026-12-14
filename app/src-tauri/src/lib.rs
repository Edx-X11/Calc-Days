// EDX Days, by Maddie/Matta (E_DX). MIT licence.
// Links to other sites open in your normal browser (tauri-plugin-opener), never inside the app.
#[cfg_attr(mobile, tauri::mobile_entry_point)]
pub fn run() {
    tauri::Builder::default()
        .plugin(tauri_plugin_opener::init())
        .run(tauri::generate_context!())
        .expect("EDX Days couldn't start");
}
