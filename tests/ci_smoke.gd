extends SceneTree
## Baseline smoke test for CI.
## Run: godot --headless --path . --script res://tests/ci_smoke.gd


func _init() -> void:
	var failures: Array[String] = []

	if not ProjectSettings.has_setting("application/config/name"):
		failures.append("application/config/name is not set in project.godot")

	var version := Engine.get_version_info()
	if version.major != 4:
		failures.append("Expected Godot 4.x, got %s" % version.string)

	if failures.is_empty():
		print("CI smoke test passed (Godot %s, project '%s')" % [
			version.string,
			ProjectSettings.get_setting("application/config/name"),
		])
		quit(0)
	else:
		for failure in failures:
			push_error("CI smoke test failed: " + failure)
		quit(1)
