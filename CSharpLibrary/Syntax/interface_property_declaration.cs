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
	// class associated with syntax rule interface-property-declaration
	//

	[DataContract]
	public class	interface_property_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-property-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-property-declaration
		{
			g_interface_property_declaration_1 = 1,	// attributes-optional new-optional type identifier '{' interface-accessors '}'

		};
		#endregion
		#region production markers associated with the syntax rule interface-property-declaration

		// markers associated with production: interface-property-declaration -> attributes-optional new-optional type identifier '{' interface-accessors '}'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_new_optional,
			m_type,
			m_identifier,
			m_interface_accessors,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-property-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule interface-property-declaration

		//
		// Constructor associated with the following production(s)
		// interface-property-declaration -> attributes-optional new-optional type identifier '{' interface-accessors '}'

		//

		public interface_property_declaration (attributes_optional p_attributes_optional, new_optional p_new_optional, type p_type, identifier p_identifier, SyntaxTreeToken p_token, interface_accessors p_interface_accessors, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._interface_property_declaration_ID, (uint) production_kind.g_interface_property_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_new_optional = p_new_optional;
			children[2] = m_type = p_type;
			children[3] = m_identifier = p_identifier;
			children[4] = m_lcb = p_token;
			children[5] = m_interface_accessors = p_interface_accessors;
			children[6] = m_rcb = p_token_1;
		}

		public interface_property_declaration () { }

		// Copy constructor

		public interface_property_declaration (interface_property_declaration p_interface_property_declaration) : base (p_interface_property_declaration.id, p_interface_property_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_property_declaration.appInfo;
			switch ((production_kind) p_interface_property_declaration.kind)
			{
				case production_kind.g_interface_property_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
					if ((children [0] = m_attributes_optional = (p_interface_property_declaration.m_attributes_optional != null) ? new attributes_optional (p_interface_property_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_new_optional = (p_interface_property_declaration.m_new_optional != null) ? new new_optional (p_interface_property_declaration.m_new_optional) : null) != null) m_new_optional.parent = this;
					if ((children [2] = m_type = (p_interface_property_declaration.m_type != null) ? new type (p_interface_property_declaration.m_type) : null) != null) m_type.parent = this;
					if ((children [3] = m_identifier = (p_interface_property_declaration.m_identifier != null) ? new identifier (p_interface_property_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [4] = m_lcb = (p_interface_property_declaration.m_lcb != null) ? new SyntaxTreeToken (p_interface_property_declaration.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [5] = m_interface_accessors = (p_interface_property_declaration.m_interface_accessors != null) ? new interface_accessors (p_interface_property_declaration.m_interface_accessors) : null) != null) m_interface_accessors.parent = this;
					if ((children [6] = m_rcb = (p_interface_property_declaration.m_rcb != null) ? new SyntaxTreeToken (p_interface_property_declaration.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_property_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_property_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_new_optional?.Dispose ();
			m_type?.Dispose ();
			m_identifier?.Dispose ();
			m_lcb?.Dispose ();
			m_interface_accessors?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-property-declaration

		// Content changing function(s) associated with production(s) of syntax rule interface-property-declaration

		//
		// Content changing function associated with following production(s)
		// interface-property-declaration -> attributes-optional new-optional type identifier '{' interface-accessors '}'

		//

		public void change(attributes_optional p_attributes_optional, new_optional p_new_optional, type p_type, identifier p_identifier, SyntaxTreeToken p_token, interface_accessors p_interface_accessors, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_property_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_new_optional = p_new_optional;
			children [2] = m_type = p_type;
			children [3] = m_identifier = p_identifier;
			children [4] = m_lcb = p_token;
			children [5] = m_interface_accessors = p_interface_accessors;
			children [6] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-property-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_new_optional != null) && m_new_optional.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_interface_accessors != null) && m_interface_accessors.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-property-declaration

		//
		// emit production tree node associated with any production of syntax rule interface-property-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_property_declaration_1:
					// emit syntax tree node associated with production
					// interface-property-declaration: attributes-optional new-optional type identifier '{' interface-accessors '}'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_new_optional.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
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
		// emit production tree node associated with any production of syntax rule interface-property-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_property_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_property_declaration_1:
					// emit syntax tree node associated with production
					// interface-property-declaration: attributes-optional new-optional type identifier '{' interface-accessors '}'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_new_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-property-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-property-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_property_declaration.production_kind kind = (interface_property_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_property_declaration.production_kind.g_interface_property_declaration_1:
					// traverse syntax tree node associated with production
					// interface-property-declaration: attributes-optional new-optional type identifier '{' interface-accessors '}'

						m_attributes_optional.Visit (visitor, appData);
						m_new_optional.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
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
			m_identifier?.reparent (this);
			m_lcb?.reparent (this);
			m_interface_accessors?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-property-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_new_optional = null;
			m_type = null;
			m_identifier = null;
			m_lcb = null;
			m_interface_accessors = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-property-declaration

		// counter of all nodes associated with syntax rule interface-property-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-property-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_new_optional")] public new_optional m_new_optional { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_interface_accessors")] public interface_accessors m_interface_accessors { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-property-declaration

		// delegate function (callback) prototype associated with syntax rule interface-property-declaration
		public delegate bool interface_property_declaration_Callback (SyntaxTreeCallbackReason reason, interface_property_declaration.production_kind kind, interface_property_declaration p_interface_property_declaration);

		// event associated with syntax rule interface-property-declaration
		public event interface_property_declaration_Callback interface_property_declaration_Event;

		// event trigger associated with syntax rule interface-property-declaration
		public bool Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason reason, interface_property_declaration.production_kind kind, interface_property_declaration p_interface_property_declaration)
		{
			bool? status = interface_property_declaration_Event?.Invoke (reason, kind, p_interface_property_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-property-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule interface-property-declaration
		//

		public void Traverse (interface_property_declaration p_interface_property_declaration)
		{
			if (p_interface_property_declaration.isLocked())
				return;
			p_interface_property_declaration.dolock();
			interface_property_declaration.production_kind kind = (interface_property_declaration.production_kind) p_interface_property_declaration.kind;
			p_interface_property_declaration.turn_reset ();
			if (Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_property_declaration))
			switch (kind)
			{
				case interface_property_declaration.production_kind.g_interface_property_declaration_1:
					// traverse syntax tree node associated with production
					// interface-property-declaration: attributes-optional new-optional type identifier '{' interface-accessors '}'

					if (Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_property_declaration))
						Traverse (p_interface_property_declaration.m_attributes_optional);
					p_interface_property_declaration.turn_inc ();
					if (Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_property_declaration))
						Traverse (p_interface_property_declaration.m_new_optional);
					p_interface_property_declaration.turn_inc ();
					if (Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_property_declaration))
						Traverse (p_interface_property_declaration.m_type);
					p_interface_property_declaration.turn_inc ();
					if (Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_property_declaration))
						Traverse (p_interface_property_declaration.m_identifier);
					p_interface_property_declaration.turn_inc ();
					if (Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_property_declaration))
						Traverse (p_interface_property_declaration.m_interface_accessors);
					p_interface_property_declaration.turn_inc ();
					Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_property_declaration);
				break;
			}
			Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_property_declaration);
			p_interface_property_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-property-declaration
		//

		public void TraverseCommon (interface_property_declaration p_interface_property_declaration)
		{
			interface_property_declaration.production_kind kind = (interface_property_declaration.production_kind) p_interface_property_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_property_declaration))
			switch (kind)
			{
				case interface_property_declaration.production_kind.g_interface_property_declaration_1:
					// traverse syntax tree node associated with production
					// interface-property-declaration: attributes-optional new-optional type identifier '{' interface-accessors '}'

						TraverseCommon (p_interface_property_declaration.m_attributes_optional);
						TraverseCommon (p_interface_property_declaration.m_new_optional);
						TraverseCommon (p_interface_property_declaration.m_type);
						TraverseCommon (p_interface_property_declaration.m_identifier);
						TraverseCommon (p_interface_property_declaration.m_lcb);
						TraverseCommon (p_interface_property_declaration.m_interface_accessors);
						TraverseCommon (p_interface_property_declaration.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_property_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-property-declaration

		//
		// create syntax tree node associated with production
		// interface-property-declaration: attributes-optional new-optional type identifier '{' interface-accessors '}'

		//

		public interface_property_declaration interface_property_declaration_1 (attributes_optional p_attributes_optional, new_optional p_new_optional, type p_type, identifier p_identifier, SyntaxTreeToken p_token, interface_accessors p_interface_accessors, SyntaxTreeToken p_token_1)
		{
			interface_property_declaration p_interface_property_declaration_ref = new interface_property_declaration(p_attributes_optional, p_new_optional, p_type, p_identifier, p_token, p_interface_accessors, p_token_1);
			p_attributes_optional.parent = p_interface_property_declaration_ref;
			p_new_optional.parent = p_interface_property_declaration_ref;
			p_type.parent = p_interface_property_declaration_ref;
			p_identifier.parent = p_interface_property_declaration_ref;
			p_token.parent = p_interface_property_declaration_ref;
			p_interface_accessors.parent = p_interface_property_declaration_ref;
			p_token_1.parent = p_interface_property_declaration_ref;
			Raise_interface_property_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_property_declaration.production_kind.g_interface_property_declaration_1, p_interface_property_declaration_ref);
			return p_interface_property_declaration_ref;
		}
		#endregion
	};
}
