import subprocess
import sys

def run_build():
    try:
        # Run dotnet build in the project directory
        result = subprocess.run(
            ['dotnet', 'build'],
            cwd=r'd:\Personal\MS3\VedhamsMidway\Event\CreateX2026',
            capture_output=True,
            text=True,
            encoding='utf-8' # Force utf-8
        )
        
        # Write stdout and stderr to a file
        with open('build_debug.txt', 'w', encoding='utf-8') as f:
            f.write("STDOUT:\n")
            f.write(result.stdout)
            f.write("\nSTDERR:\n")
            f.write(result.stderr)
            f.write(f"\nEXIT CODE: {result.returncode}\n")
            
        print(f"Build finished with exit code {result.returncode}")
        
    except Exception as e:
        with open('build_debug.txt', 'w', encoding='utf-8') as f:
            f.write(f"EXCEPTION: {str(e)}\n")
        print(f"An exception occurred: {str(e)}")

if __name__ == "__main__":
    run_build()
