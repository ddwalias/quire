function(quire_set_xercescmt_output_name)
  if(TARGET xerces-c)
    set_target_properties(xerces-c PROPERTIES
      OUTPUT_NAME "xercescmt"
      RUNTIME_OUTPUT_NAME "xercescmt"
      ARCHIVE_OUTPUT_NAME "xercescmt"
      INTERPROCEDURAL_OPTIMIZATION_RELEASE TRUE)
    target_compile_definitions(xerces-c PRIVATE UNICODE _UNICODE)
    target_compile_options(xerces-c PRIVATE $<$<CONFIG:Release>:/O2 /Gy /GS->)
  endif()
endfunction()

cmake_language(DEFER CALL quire_set_xercescmt_output_name)
