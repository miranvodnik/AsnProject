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
	// class associated with syntax rule property-declaration
	//

	[DataContract]
	public class	property_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule property-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule property-declaration
		{
			g_property_declaration_1 = 1,	// attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

		};
		#endregion
		#region production markers associated with the syntax rule property-declaration

		// markers associated with production: property-declaration -> attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_property_modifiers_optional,
			m_ref_readonly_optional,
			m_type,
			m_member_name,
			m_property_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule property-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule property-declaration

		//
		// Constructor associated with the following production(s)
		// property-declaration -> attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

		//

		public property_declaration (attributes_optional p_attributes_optional, property_modifiers_optional p_property_modifiers_optional, ref_readonly_optional p_ref_readonly_optional, type p_type, member_name p_member_name, property_body p_property_body) : base ((uint) ProductionID._property_declaration_ID, (uint) production_kind.g_property_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_property_modifiers_optional = p_property_modifiers_optional;
			children[2] = m_ref_readonly_optional = p_ref_readonly_optional;
			children[3] = m_type = p_type;
			children[4] = m_member_name = p_member_name;
			children[5] = m_property_body = p_property_body;
		}

		public property_declaration () { }

		// Copy constructor

		public property_declaration (property_declaration p_property_declaration) : base (p_property_declaration.id, p_property_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_property_declaration.appInfo;
			switch ((production_kind) p_property_declaration.kind)
			{
				case production_kind.g_property_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_attributes_optional = (p_property_declaration.m_attributes_optional != null) ? new attributes_optional (p_property_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_property_modifiers_optional = (p_property_declaration.m_property_modifiers_optional != null) ? new property_modifiers_optional (p_property_declaration.m_property_modifiers_optional) : null) != null) m_property_modifiers_optional.parent = this;
					if ((children [2] = m_ref_readonly_optional = (p_property_declaration.m_ref_readonly_optional != null) ? new ref_readonly_optional (p_property_declaration.m_ref_readonly_optional) : null) != null) m_ref_readonly_optional.parent = this;
					if ((children [3] = m_type = (p_property_declaration.m_type != null) ? new type (p_property_declaration.m_type) : null) != null) m_type.parent = this;
					if ((children [4] = m_member_name = (p_property_declaration.m_member_name != null) ? new member_name (p_property_declaration.m_member_name) : null) != null) m_member_name.parent = this;
					if ((children [5] = m_property_body = (p_property_declaration.m_property_body != null) ? new property_body (p_property_declaration.m_property_body) : null) != null) m_property_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "property_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new property_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_property_modifiers_optional?.Dispose ();
			m_ref_readonly_optional?.Dispose ();
			m_type?.Dispose ();
			m_member_name?.Dispose ();
			m_property_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule property-declaration

		// Content changing function(s) associated with production(s) of syntax rule property-declaration

		//
		// Content changing function associated with following production(s)
		// property-declaration -> attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

		//

		public void change(attributes_optional p_attributes_optional, property_modifiers_optional p_property_modifiers_optional, ref_readonly_optional p_ref_readonly_optional, type p_type, member_name p_member_name, property_body p_property_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_property_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_property_modifiers_optional = p_property_modifiers_optional;
			children [2] = m_ref_readonly_optional = p_ref_readonly_optional;
			children [3] = m_type = p_type;
			children [4] = m_member_name = p_member_name;
			children [5] = m_property_body = p_property_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule property-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_property_modifiers_optional != null) && m_property_modifiers_optional.checkInclusion (element) ||
				(m_ref_readonly_optional != null) && m_ref_readonly_optional.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_member_name != null) && m_member_name.checkInclusion (element) ||
				(m_property_body != null) && m_property_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule property-declaration

		//
		// emit production tree node associated with any production of syntax rule property-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_property_declaration_1:
					// emit syntax tree node associated with production
					// property-declaration: attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_property_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_ref_readonly_optional.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_member_name.Emit (depth - 1);
					s += " ";
					s += m_property_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule property-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "property_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_property_declaration_1:
					// emit syntax tree node associated with production
					// property-declaration: attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_property_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_ref_readonly_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_member_name.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_property_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule property-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule property-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			property_declaration.production_kind kind = (property_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case property_declaration.production_kind.g_property_declaration_1:
					// traverse syntax tree node associated with production
					// property-declaration: attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

						m_attributes_optional.Visit (visitor, appData);
						m_property_modifiers_optional.Visit (visitor, appData);
						m_ref_readonly_optional.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_member_name.Visit (visitor, appData);
						m_property_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_property_modifiers_optional?.reparent (this);
			m_ref_readonly_optional?.reparent (this);
			m_type?.reparent (this);
			m_member_name?.reparent (this);
			m_property_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule property-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_property_modifiers_optional = null;
			m_ref_readonly_optional = null;
			m_type = null;
			m_member_name = null;
			m_property_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule property-declaration

		// counter of all nodes associated with syntax rule property-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule property-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_property_modifiers_optional")] public property_modifiers_optional m_property_modifiers_optional { get; private set; }
		[DataMember (Name = "m_ref_readonly_optional")] public ref_readonly_optional m_ref_readonly_optional { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_member_name")] public member_name m_member_name { get; private set; }
		[DataMember (Name = "m_property_body")] public property_body m_property_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule property-declaration

		// delegate function (callback) prototype associated with syntax rule property-declaration
		public delegate bool property_declaration_Callback (SyntaxTreeCallbackReason reason, property_declaration.production_kind kind, property_declaration p_property_declaration);

		// event associated with syntax rule property-declaration
		public event property_declaration_Callback property_declaration_Event;

		// event trigger associated with syntax rule property-declaration
		public bool Raise_property_declaration_Event (SyntaxTreeCallbackReason reason, property_declaration.production_kind kind, property_declaration p_property_declaration)
		{
			bool? status = property_declaration_Event?.Invoke (reason, kind, p_property_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule property-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule property-declaration
		//

		public void Traverse (property_declaration p_property_declaration)
		{
			if (p_property_declaration.isLocked())
				return;
			p_property_declaration.dolock();
			property_declaration.production_kind kind = (property_declaration.production_kind) p_property_declaration.kind;
			p_property_declaration.turn_reset ();
			if (Raise_property_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_property_declaration))
			switch (kind)
			{
				case property_declaration.production_kind.g_property_declaration_1:
					// traverse syntax tree node associated with production
					// property-declaration: attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

					if (Raise_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_declaration))
						Traverse (p_property_declaration.m_attributes_optional);
					p_property_declaration.turn_inc ();
					if (Raise_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_declaration))
						Traverse (p_property_declaration.m_property_modifiers_optional);
					p_property_declaration.turn_inc ();
					if (Raise_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_declaration))
						Traverse (p_property_declaration.m_ref_readonly_optional);
					p_property_declaration.turn_inc ();
					if (Raise_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_declaration))
						Traverse (p_property_declaration.m_type);
					p_property_declaration.turn_inc ();
					if (Raise_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_declaration))
						Traverse (p_property_declaration.m_member_name);
					p_property_declaration.turn_inc ();
					if (Raise_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_declaration))
						Traverse (p_property_declaration.m_property_body);
					p_property_declaration.turn_inc ();
					Raise_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_declaration);
				break;
			}
			Raise_property_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_property_declaration);
			p_property_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule property-declaration
		//

		public void TraverseCommon (property_declaration p_property_declaration)
		{
			property_declaration.production_kind kind = (property_declaration.production_kind) p_property_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_property_declaration))
			switch (kind)
			{
				case property_declaration.production_kind.g_property_declaration_1:
					// traverse syntax tree node associated with production
					// property-declaration: attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

						TraverseCommon (p_property_declaration.m_attributes_optional);
						TraverseCommon (p_property_declaration.m_property_modifiers_optional);
						TraverseCommon (p_property_declaration.m_ref_readonly_optional);
						TraverseCommon (p_property_declaration.m_type);
						TraverseCommon (p_property_declaration.m_member_name);
						TraverseCommon (p_property_declaration.m_property_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_property_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule property-declaration

		//
		// create syntax tree node associated with production
		// property-declaration: attributes-optional property-modifiers-optional ref-readonly-optional type member-name property-body

		//

		public property_declaration property_declaration_1 (attributes_optional p_attributes_optional, property_modifiers_optional p_property_modifiers_optional, ref_readonly_optional p_ref_readonly_optional, type p_type, member_name p_member_name, property_body p_property_body)
		{
			property_declaration p_property_declaration_ref = new property_declaration(p_attributes_optional, p_property_modifiers_optional, p_ref_readonly_optional, p_type, p_member_name, p_property_body);
			p_attributes_optional.parent = p_property_declaration_ref;
			p_property_modifiers_optional.parent = p_property_declaration_ref;
			p_ref_readonly_optional.parent = p_property_declaration_ref;
			p_type.parent = p_property_declaration_ref;
			p_member_name.parent = p_property_declaration_ref;
			p_property_body.parent = p_property_declaration_ref;
			Raise_property_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_declaration.production_kind.g_property_declaration_1, p_property_declaration_ref);
			return p_property_declaration_ref;
		}
		#endregion
	};
}
