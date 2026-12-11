//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule struct-member-declaration
	//

	[DataContract]
	public class	struct_member_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule struct-member-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule struct-member-declaration
		{
			g_struct_member_declaration_1 = 1,	// constant-declaration

			g_struct_member_declaration_2 = 2,	// field-declaration

			g_struct_member_declaration_3 = 3,	// method-declaration

			g_struct_member_declaration_4 = 4,	// property-declaration

			g_struct_member_declaration_5 = 5,	// event-declaration

			g_struct_member_declaration_6 = 6,	// indexer-declaration

			g_struct_member_declaration_7 = 7,	// operator-declaration

			g_struct_member_declaration_8 = 8,	// constructor-declaration

			g_struct_member_declaration_9 = 9,	// static-constructor-declaration

			g_struct_member_declaration_10 = 10,	// type-declaration

			g_struct_member_declaration_11 = 11,	// fixed-size-buffer-declaration

		};
		#endregion
		#region production markers associated with the syntax rule struct-member-declaration

		// markers associated with production: struct-member-declaration -> constant-declaration

		public enum production_marker_1 : ushort
		{
			m_constant_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> field-declaration

		public enum production_marker_2 : ushort
		{
			m_field_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> method-declaration

		public enum production_marker_3 : ushort
		{
			m_method_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> property-declaration

		public enum production_marker_4 : ushort
		{
			m_property_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> event-declaration

		public enum production_marker_5 : ushort
		{
			m_event_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> indexer-declaration

		public enum production_marker_6 : ushort
		{
			m_indexer_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> operator-declaration

		public enum production_marker_7 : ushort
		{
			m_operator_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> constructor-declaration

		public enum production_marker_8 : ushort
		{
			m_constructor_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> static-constructor-declaration

		public enum production_marker_9 : ushort
		{
			m_static_constructor_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> type-declaration

		public enum production_marker_10 : ushort
		{
			m_type_declaration,
			final
		};

		// markers associated with production: struct-member-declaration -> fixed-size-buffer-declaration

		public enum production_marker_11 : ushort
		{
			m_fixed_size_buffer_declaration,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule struct-member-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule struct-member-declaration

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> constant-declaration

		//

		public struct_member_declaration (constant_declaration p_constant_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constant_declaration = p_constant_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> field-declaration

		//

		public struct_member_declaration (field_declaration p_field_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_field_declaration = p_field_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> method-declaration

		//

		public struct_member_declaration (method_declaration p_method_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_method_declaration = p_method_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> property-declaration

		//

		public struct_member_declaration (property_declaration p_property_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_property_declaration = p_property_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> event-declaration

		//

		public struct_member_declaration (event_declaration p_event_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_event_declaration = p_event_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> indexer-declaration

		//

		public struct_member_declaration (indexer_declaration p_indexer_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_indexer_declaration = p_indexer_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> operator-declaration

		//

		public struct_member_declaration (operator_declaration p_operator_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_operator_declaration = p_operator_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> constructor-declaration

		//

		public struct_member_declaration (constructor_declaration p_constructor_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_8)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constructor_declaration = p_constructor_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> static-constructor-declaration

		//

		public struct_member_declaration (static_constructor_declaration p_static_constructor_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_9)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_static_constructor_declaration = p_static_constructor_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> type-declaration

		//

		public struct_member_declaration (type_declaration p_type_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_10)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_declaration = p_type_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// struct-member-declaration -> fixed-size-buffer-declaration

		//

		public struct_member_declaration (fixed_size_buffer_declaration p_fixed_size_buffer_declaration) : base ((uint) ProductionID._struct_member_declaration_ID, (uint) production_kind.g_struct_member_declaration_11)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_fixed_size_buffer_declaration = p_fixed_size_buffer_declaration;
		}

		public struct_member_declaration () { }

		// Copy constructor

		public struct_member_declaration (struct_member_declaration p_struct_member_declaration) : base (p_struct_member_declaration.id, p_struct_member_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_struct_member_declaration.appInfo;
			switch ((production_kind) p_struct_member_declaration.kind)
			{
				case production_kind.g_struct_member_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constant_declaration = (p_struct_member_declaration.m_constant_declaration != null) ? new constant_declaration (p_struct_member_declaration.m_constant_declaration) : null) != null) m_constant_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_field_declaration = (p_struct_member_declaration.m_field_declaration != null) ? new field_declaration (p_struct_member_declaration.m_field_declaration) : null) != null) m_field_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_method_declaration = (p_struct_member_declaration.m_method_declaration != null) ? new method_declaration (p_struct_member_declaration.m_method_declaration) : null) != null) m_method_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_property_declaration = (p_struct_member_declaration.m_property_declaration != null) ? new property_declaration (p_struct_member_declaration.m_property_declaration) : null) != null) m_property_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_event_declaration = (p_struct_member_declaration.m_event_declaration != null) ? new event_declaration (p_struct_member_declaration.m_event_declaration) : null) != null) m_event_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_indexer_declaration = (p_struct_member_declaration.m_indexer_declaration != null) ? new indexer_declaration (p_struct_member_declaration.m_indexer_declaration) : null) != null) m_indexer_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_operator_declaration = (p_struct_member_declaration.m_operator_declaration != null) ? new operator_declaration (p_struct_member_declaration.m_operator_declaration) : null) != null) m_operator_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constructor_declaration = (p_struct_member_declaration.m_constructor_declaration != null) ? new constructor_declaration (p_struct_member_declaration.m_constructor_declaration) : null) != null) m_constructor_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_static_constructor_declaration = (p_struct_member_declaration.m_static_constructor_declaration != null) ? new static_constructor_declaration (p_struct_member_declaration.m_static_constructor_declaration) : null) != null) m_static_constructor_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_10:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_declaration = (p_struct_member_declaration.m_type_declaration != null) ? new type_declaration (p_struct_member_declaration.m_type_declaration) : null) != null) m_type_declaration.parent = this;
					break;
				case production_kind.g_struct_member_declaration_11:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_fixed_size_buffer_declaration = (p_struct_member_declaration.m_fixed_size_buffer_declaration != null) ? new fixed_size_buffer_declaration (p_struct_member_declaration.m_fixed_size_buffer_declaration) : null) != null) m_fixed_size_buffer_declaration.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "struct_member_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new struct_member_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_constant_declaration?.Dispose ();
			m_field_declaration?.Dispose ();
			m_method_declaration?.Dispose ();
			m_property_declaration?.Dispose ();
			m_event_declaration?.Dispose ();
			m_indexer_declaration?.Dispose ();
			m_operator_declaration?.Dispose ();
			m_constructor_declaration?.Dispose ();
			m_static_constructor_declaration?.Dispose ();
			m_type_declaration?.Dispose ();
			m_fixed_size_buffer_declaration?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule struct-member-declaration

		// Content changing function(s) associated with production(s) of syntax rule struct-member-declaration

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> constant-declaration

		//

		public void change(constant_declaration p_constant_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constant_declaration = p_constant_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> field-declaration

		//

		public void change(field_declaration p_field_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_field_declaration = p_field_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> method-declaration

		//

		public void change(method_declaration p_method_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_method_declaration = p_method_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> property-declaration

		//

		public void change(property_declaration p_property_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_property_declaration = p_property_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> event-declaration

		//

		public void change(event_declaration p_event_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_event_declaration = p_event_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> indexer-declaration

		//

		public void change(indexer_declaration p_indexer_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_indexer_declaration = p_indexer_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> operator-declaration

		//

		public void change(operator_declaration p_operator_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_operator_declaration = p_operator_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> constructor-declaration

		//

		public void change(constructor_declaration p_constructor_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_8;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constructor_declaration = p_constructor_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> static-constructor-declaration

		//

		public void change(static_constructor_declaration p_static_constructor_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_9;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_static_constructor_declaration = p_static_constructor_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> type-declaration

		//

		public void change(type_declaration p_type_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_10;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_declaration = p_type_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-member-declaration -> fixed-size-buffer-declaration

		//

		public void change(fixed_size_buffer_declaration p_fixed_size_buffer_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_member_declaration_11;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_fixed_size_buffer_declaration = p_fixed_size_buffer_declaration;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule struct-member-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_constant_declaration != null) && m_constant_declaration.checkInclusion (element) ||
				(m_field_declaration != null) && m_field_declaration.checkInclusion (element) ||
				(m_method_declaration != null) && m_method_declaration.checkInclusion (element) ||
				(m_property_declaration != null) && m_property_declaration.checkInclusion (element) ||
				(m_event_declaration != null) && m_event_declaration.checkInclusion (element) ||
				(m_indexer_declaration != null) && m_indexer_declaration.checkInclusion (element) ||
				(m_operator_declaration != null) && m_operator_declaration.checkInclusion (element) ||
				(m_constructor_declaration != null) && m_constructor_declaration.checkInclusion (element) ||
				(m_static_constructor_declaration != null) && m_static_constructor_declaration.checkInclusion (element) ||
				(m_type_declaration != null) && m_type_declaration.checkInclusion (element) ||
				(m_fixed_size_buffer_declaration != null) && m_fixed_size_buffer_declaration.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule struct-member-declaration

		//
		// emit production tree node associated with any production of syntax rule struct-member-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_struct_member_declaration_1:
					// emit syntax tree node associated with production
					// struct-member-declaration: constant-declaration

					s += m_constant_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_2:
					// emit syntax tree node associated with production
					// struct-member-declaration: field-declaration

					s += m_field_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_3:
					// emit syntax tree node associated with production
					// struct-member-declaration: method-declaration

					s += m_method_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_4:
					// emit syntax tree node associated with production
					// struct-member-declaration: property-declaration

					s += m_property_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_5:
					// emit syntax tree node associated with production
					// struct-member-declaration: event-declaration

					s += m_event_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_6:
					// emit syntax tree node associated with production
					// struct-member-declaration: indexer-declaration

					s += m_indexer_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_7:
					// emit syntax tree node associated with production
					// struct-member-declaration: operator-declaration

					s += m_operator_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_8:
					// emit syntax tree node associated with production
					// struct-member-declaration: constructor-declaration

					s += m_constructor_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_9:
					// emit syntax tree node associated with production
					// struct-member-declaration: static-constructor-declaration

					s += m_static_constructor_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_10:
					// emit syntax tree node associated with production
					// struct-member-declaration: type-declaration

					s += m_type_declaration.Emit (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_11:
					// emit syntax tree node associated with production
					// struct-member-declaration: fixed-size-buffer-declaration

					s += m_fixed_size_buffer_declaration.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule struct-member-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "struct_member_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_struct_member_declaration_1:
					// emit syntax tree node associated with production
					// struct-member-declaration: constant-declaration

					s += m_constant_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_2:
					// emit syntax tree node associated with production
					// struct-member-declaration: field-declaration

					s += m_field_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_3:
					// emit syntax tree node associated with production
					// struct-member-declaration: method-declaration

					s += m_method_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_4:
					// emit syntax tree node associated with production
					// struct-member-declaration: property-declaration

					s += m_property_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_5:
					// emit syntax tree node associated with production
					// struct-member-declaration: event-declaration

					s += m_event_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_6:
					// emit syntax tree node associated with production
					// struct-member-declaration: indexer-declaration

					s += m_indexer_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_7:
					// emit syntax tree node associated with production
					// struct-member-declaration: operator-declaration

					s += m_operator_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_8:
					// emit syntax tree node associated with production
					// struct-member-declaration: constructor-declaration

					s += m_constructor_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_9:
					// emit syntax tree node associated with production
					// struct-member-declaration: static-constructor-declaration

					s += m_static_constructor_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_10:
					// emit syntax tree node associated with production
					// struct-member-declaration: type-declaration

					s += m_type_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_struct_member_declaration_11:
					// emit syntax tree node associated with production
					// struct-member-declaration: fixed-size-buffer-declaration

					s += m_fixed_size_buffer_declaration.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule struct-member-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule struct-member-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			struct_member_declaration.production_kind kind = (struct_member_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case struct_member_declaration.production_kind.g_struct_member_declaration_1:
					// traverse syntax tree node associated with production
					// struct-member-declaration: constant-declaration

						m_constant_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_2:
					// traverse syntax tree node associated with production
					// struct-member-declaration: field-declaration

						m_field_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_3:
					// traverse syntax tree node associated with production
					// struct-member-declaration: method-declaration

						m_method_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_4:
					// traverse syntax tree node associated with production
					// struct-member-declaration: property-declaration

						m_property_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_5:
					// traverse syntax tree node associated with production
					// struct-member-declaration: event-declaration

						m_event_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_6:
					// traverse syntax tree node associated with production
					// struct-member-declaration: indexer-declaration

						m_indexer_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_7:
					// traverse syntax tree node associated with production
					// struct-member-declaration: operator-declaration

						m_operator_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_8:
					// traverse syntax tree node associated with production
					// struct-member-declaration: constructor-declaration

						m_constructor_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_9:
					// traverse syntax tree node associated with production
					// struct-member-declaration: static-constructor-declaration

						m_static_constructor_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_10:
					// traverse syntax tree node associated with production
					// struct-member-declaration: type-declaration

						m_type_declaration.Visit (visitor, appData);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_11:
					// traverse syntax tree node associated with production
					// struct-member-declaration: fixed-size-buffer-declaration

						m_fixed_size_buffer_declaration.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_constant_declaration?.reparent (this);
			m_field_declaration?.reparent (this);
			m_method_declaration?.reparent (this);
			m_property_declaration?.reparent (this);
			m_event_declaration?.reparent (this);
			m_indexer_declaration?.reparent (this);
			m_operator_declaration?.reparent (this);
			m_constructor_declaration?.reparent (this);
			m_static_constructor_declaration?.reparent (this);
			m_type_declaration?.reparent (this);
			m_fixed_size_buffer_declaration?.reparent (this);
		}

		//
		// initialize object associated with syntax rule struct-member-declaration
		//

		public void _init ()
		{
			m_constant_declaration = null;
			m_field_declaration = null;
			m_method_declaration = null;
			m_property_declaration = null;
			m_event_declaration = null;
			m_indexer_declaration = null;
			m_operator_declaration = null;
			m_constructor_declaration = null;
			m_static_constructor_declaration = null;
			m_type_declaration = null;
			m_fixed_size_buffer_declaration = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule struct-member-declaration

		// counter of all nodes associated with syntax rule struct-member-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule struct-member-declaration
		[DataMember (Name = "m_constant_declaration")] public constant_declaration m_constant_declaration { get; private set; }
		[DataMember (Name = "m_field_declaration")] public field_declaration m_field_declaration { get; private set; }
		[DataMember (Name = "m_method_declaration")] public method_declaration m_method_declaration { get; private set; }
		[DataMember (Name = "m_property_declaration")] public property_declaration m_property_declaration { get; private set; }
		[DataMember (Name = "m_event_declaration")] public event_declaration m_event_declaration { get; private set; }
		[DataMember (Name = "m_indexer_declaration")] public indexer_declaration m_indexer_declaration { get; private set; }
		[DataMember (Name = "m_operator_declaration")] public operator_declaration m_operator_declaration { get; private set; }
		[DataMember (Name = "m_constructor_declaration")] public constructor_declaration m_constructor_declaration { get; private set; }
		[DataMember (Name = "m_static_constructor_declaration")] public static_constructor_declaration m_static_constructor_declaration { get; private set; }
		[DataMember (Name = "m_type_declaration")] public type_declaration m_type_declaration { get; private set; }
		[DataMember (Name = "m_fixed_size_buffer_declaration")] public fixed_size_buffer_declaration m_fixed_size_buffer_declaration { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule struct-member-declaration

		// delegate function (callback) prototype associated with syntax rule struct-member-declaration
		public delegate bool struct_member_declaration_Callback (SyntaxTreeCallbackReason reason, struct_member_declaration.production_kind kind, struct_member_declaration p_struct_member_declaration);

		// event associated with syntax rule struct-member-declaration
		public event struct_member_declaration_Callback struct_member_declaration_Event;

		// event trigger associated with syntax rule struct-member-declaration
		public bool Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason reason, struct_member_declaration.production_kind kind, struct_member_declaration p_struct_member_declaration)
		{
			bool? status = struct_member_declaration_Event?.Invoke (reason, kind, p_struct_member_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule struct-member-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule struct-member-declaration
		//

		public void Traverse (struct_member_declaration p_struct_member_declaration)
		{
			if (p_struct_member_declaration.isLocked())
				return;
			p_struct_member_declaration.dolock();
			struct_member_declaration.production_kind kind = (struct_member_declaration.production_kind) p_struct_member_declaration.kind;
			p_struct_member_declaration.turn_reset ();
			if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_struct_member_declaration))
			switch (kind)
			{
				case struct_member_declaration.production_kind.g_struct_member_declaration_1:
					// traverse syntax tree node associated with production
					// struct-member-declaration: constant-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_constant_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_2:
					// traverse syntax tree node associated with production
					// struct-member-declaration: field-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_field_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_3:
					// traverse syntax tree node associated with production
					// struct-member-declaration: method-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_method_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_4:
					// traverse syntax tree node associated with production
					// struct-member-declaration: property-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_property_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_5:
					// traverse syntax tree node associated with production
					// struct-member-declaration: event-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_event_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_6:
					// traverse syntax tree node associated with production
					// struct-member-declaration: indexer-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_indexer_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_7:
					// traverse syntax tree node associated with production
					// struct-member-declaration: operator-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_operator_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_8:
					// traverse syntax tree node associated with production
					// struct-member-declaration: constructor-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_constructor_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_9:
					// traverse syntax tree node associated with production
					// struct-member-declaration: static-constructor-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_static_constructor_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_10:
					// traverse syntax tree node associated with production
					// struct-member-declaration: type-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_type_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_11:
					// traverse syntax tree node associated with production
					// struct-member-declaration: fixed-size-buffer-declaration

					if (Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration))
						Traverse (p_struct_member_declaration.m_fixed_size_buffer_declaration);
					p_struct_member_declaration.turn_inc ();
					Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_member_declaration);
				break;
			}
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_struct_member_declaration);
			p_struct_member_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule struct-member-declaration
		//

		public void TraverseCommon (struct_member_declaration p_struct_member_declaration)
		{
			struct_member_declaration.production_kind kind = (struct_member_declaration.production_kind) p_struct_member_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_struct_member_declaration))
			switch (kind)
			{
				case struct_member_declaration.production_kind.g_struct_member_declaration_1:
					// traverse syntax tree node associated with production
					// struct-member-declaration: constant-declaration

						TraverseCommon (p_struct_member_declaration.m_constant_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_2:
					// traverse syntax tree node associated with production
					// struct-member-declaration: field-declaration

						TraverseCommon (p_struct_member_declaration.m_field_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_3:
					// traverse syntax tree node associated with production
					// struct-member-declaration: method-declaration

						TraverseCommon (p_struct_member_declaration.m_method_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_4:
					// traverse syntax tree node associated with production
					// struct-member-declaration: property-declaration

						TraverseCommon (p_struct_member_declaration.m_property_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_5:
					// traverse syntax tree node associated with production
					// struct-member-declaration: event-declaration

						TraverseCommon (p_struct_member_declaration.m_event_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_6:
					// traverse syntax tree node associated with production
					// struct-member-declaration: indexer-declaration

						TraverseCommon (p_struct_member_declaration.m_indexer_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_7:
					// traverse syntax tree node associated with production
					// struct-member-declaration: operator-declaration

						TraverseCommon (p_struct_member_declaration.m_operator_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_8:
					// traverse syntax tree node associated with production
					// struct-member-declaration: constructor-declaration

						TraverseCommon (p_struct_member_declaration.m_constructor_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_9:
					// traverse syntax tree node associated with production
					// struct-member-declaration: static-constructor-declaration

						TraverseCommon (p_struct_member_declaration.m_static_constructor_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_10:
					// traverse syntax tree node associated with production
					// struct-member-declaration: type-declaration

						TraverseCommon (p_struct_member_declaration.m_type_declaration);
				break;
				case struct_member_declaration.production_kind.g_struct_member_declaration_11:
					// traverse syntax tree node associated with production
					// struct-member-declaration: fixed-size-buffer-declaration

						TraverseCommon (p_struct_member_declaration.m_fixed_size_buffer_declaration);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_struct_member_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule struct-member-declaration

		//
		// create syntax tree node associated with production
		// struct-member-declaration: constant-declaration

		//

		public struct_member_declaration struct_member_declaration_1 (constant_declaration p_constant_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_constant_declaration);
			p_constant_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_1, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: field-declaration

		//

		public struct_member_declaration struct_member_declaration_2 (field_declaration p_field_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_field_declaration);
			p_field_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_2, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: method-declaration

		//

		public struct_member_declaration struct_member_declaration_3 (method_declaration p_method_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_method_declaration);
			p_method_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_3, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: property-declaration

		//

		public struct_member_declaration struct_member_declaration_4 (property_declaration p_property_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_property_declaration);
			p_property_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_4, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: event-declaration

		//

		public struct_member_declaration struct_member_declaration_5 (event_declaration p_event_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_event_declaration);
			p_event_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_5, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: indexer-declaration

		//

		public struct_member_declaration struct_member_declaration_6 (indexer_declaration p_indexer_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_indexer_declaration);
			p_indexer_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_6, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: operator-declaration

		//

		public struct_member_declaration struct_member_declaration_7 (operator_declaration p_operator_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_operator_declaration);
			p_operator_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_7, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: constructor-declaration

		//

		public struct_member_declaration struct_member_declaration_8 (constructor_declaration p_constructor_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_constructor_declaration);
			p_constructor_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_8, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: static-constructor-declaration

		//

		public struct_member_declaration struct_member_declaration_9 (static_constructor_declaration p_static_constructor_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_static_constructor_declaration);
			p_static_constructor_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_9, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: type-declaration

		//

		public struct_member_declaration struct_member_declaration_10 (type_declaration p_type_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_type_declaration);
			p_type_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_10, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-member-declaration: fixed-size-buffer-declaration

		//

		public struct_member_declaration struct_member_declaration_11 (fixed_size_buffer_declaration p_fixed_size_buffer_declaration)
		{
			struct_member_declaration p_struct_member_declaration_ref = new struct_member_declaration(p_fixed_size_buffer_declaration);
			p_fixed_size_buffer_declaration.parent = p_struct_member_declaration_ref;
			Raise_struct_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_member_declaration.production_kind.g_struct_member_declaration_11, p_struct_member_declaration_ref);
			return p_struct_member_declaration_ref;
		}
		#endregion
	};
}
