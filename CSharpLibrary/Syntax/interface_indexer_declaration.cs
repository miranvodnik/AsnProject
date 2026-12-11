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
	// class associated with syntax rule interface-indexer-declaration
	//

	[DataContract]
	public class	interface_indexer_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-indexer-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-indexer-declaration
		{
			g_interface_indexer_declaration_1 = 1,	// attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

		};
		#endregion
		#region production markers associated with the syntax rule interface-indexer-declaration

		// markers associated with production: interface-indexer-declaration -> attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_new_optional,
			m_type,
			m_formal_parameter_list,
			m_interface_accessors,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-indexer-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule interface-indexer-declaration

		//
		// Constructor associated with the following production(s)
		// interface-indexer-declaration -> attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

		//

		public interface_indexer_declaration (attributes_optional p_attributes_optional, new_optional p_new_optional, type p_type, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, formal_parameter_list p_formal_parameter_list, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, interface_accessors p_interface_accessors, SyntaxTreeToken p_token_4) : base ((uint) ProductionID._interface_indexer_declaration_ID, (uint) production_kind.g_interface_indexer_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 10);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_new_optional = p_new_optional;
			children[2] = m_type = p_type;
			children[3] = m_this = p_token;
			children[4] = m_lab = p_token_1;
			children[5] = m_formal_parameter_list = p_formal_parameter_list;
			children[6] = m_rab = p_token_2;
			children[7] = m_lcb = p_token_3;
			children[8] = m_interface_accessors = p_interface_accessors;
			children[9] = m_rcb = p_token_4;
		}

		public interface_indexer_declaration () { }

		// Copy constructor

		public interface_indexer_declaration (interface_indexer_declaration p_interface_indexer_declaration) : base (p_interface_indexer_declaration.id, p_interface_indexer_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_indexer_declaration.appInfo;
			switch ((production_kind) p_interface_indexer_declaration.kind)
			{
				case production_kind.g_interface_indexer_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 10);
					if ((children [0] = m_attributes_optional = (p_interface_indexer_declaration.m_attributes_optional != null) ? new attributes_optional (p_interface_indexer_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_new_optional = (p_interface_indexer_declaration.m_new_optional != null) ? new new_optional (p_interface_indexer_declaration.m_new_optional) : null) != null) m_new_optional.parent = this;
					if ((children [2] = m_type = (p_interface_indexer_declaration.m_type != null) ? new type (p_interface_indexer_declaration.m_type) : null) != null) m_type.parent = this;
					if ((children [3] = m_this = (p_interface_indexer_declaration.m_this != null) ? new SyntaxTreeToken (p_interface_indexer_declaration.m_this) : null) != null) m_this.parent = this;
					if ((children [4] = m_lab = (p_interface_indexer_declaration.m_lab != null) ? new SyntaxTreeToken (p_interface_indexer_declaration.m_lab) : null) != null) m_lab.parent = this;
					if ((children [5] = m_formal_parameter_list = (p_interface_indexer_declaration.m_formal_parameter_list != null) ? new formal_parameter_list (p_interface_indexer_declaration.m_formal_parameter_list) : null) != null) m_formal_parameter_list.parent = this;
					if ((children [6] = m_rab = (p_interface_indexer_declaration.m_rab != null) ? new SyntaxTreeToken (p_interface_indexer_declaration.m_rab) : null) != null) m_rab.parent = this;
					if ((children [7] = m_lcb = (p_interface_indexer_declaration.m_lcb != null) ? new SyntaxTreeToken (p_interface_indexer_declaration.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [8] = m_interface_accessors = (p_interface_indexer_declaration.m_interface_accessors != null) ? new interface_accessors (p_interface_indexer_declaration.m_interface_accessors) : null) != null) m_interface_accessors.parent = this;
					if ((children [9] = m_rcb = (p_interface_indexer_declaration.m_rcb != null) ? new SyntaxTreeToken (p_interface_indexer_declaration.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_indexer_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_indexer_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_new_optional?.Dispose ();
			m_type?.Dispose ();
			m_this?.Dispose ();
			m_lab?.Dispose ();
			m_formal_parameter_list?.Dispose ();
			m_rab?.Dispose ();
			m_lcb?.Dispose ();
			m_interface_accessors?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-indexer-declaration

		// Content changing function(s) associated with production(s) of syntax rule interface-indexer-declaration

		//
		// Content changing function associated with following production(s)
		// interface-indexer-declaration -> attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

		//

		public void change(attributes_optional p_attributes_optional, new_optional p_new_optional, type p_type, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, formal_parameter_list p_formal_parameter_list, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, interface_accessors p_interface_accessors, SyntaxTreeToken p_token_4)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_indexer_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 10);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_new_optional = p_new_optional;
			children [2] = m_type = p_type;
			children [3] = m_this = p_token;
			children [4] = m_lab = p_token_1;
			children [5] = m_formal_parameter_list = p_formal_parameter_list;
			children [6] = m_rab = p_token_2;
			children [7] = m_lcb = p_token_3;
			children [8] = m_interface_accessors = p_interface_accessors;
			children [9] = m_rcb = p_token_4;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-indexer-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_new_optional != null) && m_new_optional.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_this != null) && m_this.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_formal_parameter_list != null) && m_formal_parameter_list.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_interface_accessors != null) && m_interface_accessors.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-indexer-declaration

		//
		// emit production tree node associated with any production of syntax rule interface-indexer-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_indexer_declaration_1:
					// emit syntax tree node associated with production
					// interface-indexer-declaration: attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_new_optional.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_this.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_formal_parameter_list.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
					s += " ";
					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_interface_accessors.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-indexer-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_indexer_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_indexer_declaration_1:
					// emit syntax tree node associated with production
					// interface-indexer-declaration: attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_new_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "this";
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_formal_parameter_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
					s += ' ';
					s += "lcb";
					s += ' ';
					s += m_interface_accessors.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-indexer-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-indexer-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_indexer_declaration.production_kind kind = (interface_indexer_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_indexer_declaration.production_kind.g_interface_indexer_declaration_1:
					// traverse syntax tree node associated with production
					// interface-indexer-declaration: attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

						m_attributes_optional.Visit (visitor, appData);
						m_new_optional.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_this.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_formal_parameter_list.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
						m_lcb.Visit (visitor, appData);
						m_interface_accessors.Visit (visitor, appData);
						m_rcb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_new_optional?.reparent (this);
			m_type?.reparent (this);
			m_this?.reparent (this);
			m_lab?.reparent (this);
			m_formal_parameter_list?.reparent (this);
			m_rab?.reparent (this);
			m_lcb?.reparent (this);
			m_interface_accessors?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-indexer-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_new_optional = null;
			m_type = null;
			m_this = null;
			m_lab = null;
			m_formal_parameter_list = null;
			m_rab = null;
			m_lcb = null;
			m_interface_accessors = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-indexer-declaration

		// counter of all nodes associated with syntax rule interface-indexer-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-indexer-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_new_optional")] public new_optional m_new_optional { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_this")] public SyntaxTreeToken m_this { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_formal_parameter_list")] public formal_parameter_list m_formal_parameter_list { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_interface_accessors")] public interface_accessors m_interface_accessors { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-indexer-declaration

		// delegate function (callback) prototype associated with syntax rule interface-indexer-declaration
		public delegate bool interface_indexer_declaration_Callback (SyntaxTreeCallbackReason reason, interface_indexer_declaration.production_kind kind, interface_indexer_declaration p_interface_indexer_declaration);

		// event associated with syntax rule interface-indexer-declaration
		public event interface_indexer_declaration_Callback interface_indexer_declaration_Event;

		// event trigger associated with syntax rule interface-indexer-declaration
		public bool Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason reason, interface_indexer_declaration.production_kind kind, interface_indexer_declaration p_interface_indexer_declaration)
		{
			bool? status = interface_indexer_declaration_Event?.Invoke (reason, kind, p_interface_indexer_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-indexer-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule interface-indexer-declaration
		//

		public void Traverse (interface_indexer_declaration p_interface_indexer_declaration)
		{
			if (p_interface_indexer_declaration.isLocked())
				return;
			p_interface_indexer_declaration.dolock();
			interface_indexer_declaration.production_kind kind = (interface_indexer_declaration.production_kind) p_interface_indexer_declaration.kind;
			p_interface_indexer_declaration.turn_reset ();
			if (Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_indexer_declaration))
			switch (kind)
			{
				case interface_indexer_declaration.production_kind.g_interface_indexer_declaration_1:
					// traverse syntax tree node associated with production
					// interface-indexer-declaration: attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

					if (Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_indexer_declaration))
						Traverse (p_interface_indexer_declaration.m_attributes_optional);
					p_interface_indexer_declaration.turn_inc ();
					if (Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_indexer_declaration))
						Traverse (p_interface_indexer_declaration.m_new_optional);
					p_interface_indexer_declaration.turn_inc ();
					if (Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_indexer_declaration))
						Traverse (p_interface_indexer_declaration.m_type);
					p_interface_indexer_declaration.turn_inc ();
					if (Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_indexer_declaration))
						Traverse (p_interface_indexer_declaration.m_formal_parameter_list);
					p_interface_indexer_declaration.turn_inc ();
					if (Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_indexer_declaration))
						Traverse (p_interface_indexer_declaration.m_interface_accessors);
					p_interface_indexer_declaration.turn_inc ();
					Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_indexer_declaration);
				break;
			}
			Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_indexer_declaration);
			p_interface_indexer_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-indexer-declaration
		//

		public void TraverseCommon (interface_indexer_declaration p_interface_indexer_declaration)
		{
			interface_indexer_declaration.production_kind kind = (interface_indexer_declaration.production_kind) p_interface_indexer_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_indexer_declaration))
			switch (kind)
			{
				case interface_indexer_declaration.production_kind.g_interface_indexer_declaration_1:
					// traverse syntax tree node associated with production
					// interface-indexer-declaration: attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

						TraverseCommon (p_interface_indexer_declaration.m_attributes_optional);
						TraverseCommon (p_interface_indexer_declaration.m_new_optional);
						TraverseCommon (p_interface_indexer_declaration.m_type);
						TraverseCommon (p_interface_indexer_declaration.m_this);
						TraverseCommon (p_interface_indexer_declaration.m_lab);
						TraverseCommon (p_interface_indexer_declaration.m_formal_parameter_list);
						TraverseCommon (p_interface_indexer_declaration.m_rab);
						TraverseCommon (p_interface_indexer_declaration.m_lcb);
						TraverseCommon (p_interface_indexer_declaration.m_interface_accessors);
						TraverseCommon (p_interface_indexer_declaration.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_indexer_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-indexer-declaration

		//
		// create syntax tree node associated with production
		// interface-indexer-declaration: attributes-optional new-optional type this '[' formal-parameter-list ']' '{' interface-accessors '}'

		//

		public interface_indexer_declaration interface_indexer_declaration_1 (attributes_optional p_attributes_optional, new_optional p_new_optional, type p_type, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, formal_parameter_list p_formal_parameter_list, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, interface_accessors p_interface_accessors, SyntaxTreeToken p_token_4)
		{
			interface_indexer_declaration p_interface_indexer_declaration_ref = new interface_indexer_declaration(p_attributes_optional, p_new_optional, p_type, p_token, p_token_1, p_formal_parameter_list, p_token_2, p_token_3, p_interface_accessors, p_token_4);
			p_attributes_optional.parent = p_interface_indexer_declaration_ref;
			p_new_optional.parent = p_interface_indexer_declaration_ref;
			p_type.parent = p_interface_indexer_declaration_ref;
			p_token.parent = p_interface_indexer_declaration_ref;
			p_token_1.parent = p_interface_indexer_declaration_ref;
			p_formal_parameter_list.parent = p_interface_indexer_declaration_ref;
			p_token_2.parent = p_interface_indexer_declaration_ref;
			p_token_3.parent = p_interface_indexer_declaration_ref;
			p_interface_accessors.parent = p_interface_indexer_declaration_ref;
			p_token_4.parent = p_interface_indexer_declaration_ref;
			Raise_interface_indexer_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_indexer_declaration.production_kind.g_interface_indexer_declaration_1, p_interface_indexer_declaration_ref);
			return p_interface_indexer_declaration_ref;
		}
		#endregion
	};
}
