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
	// class associated with syntax rule interface-event-declaration
	//

	[DataContract]
	public class	interface_event_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-event-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-event-declaration
		{
			g_interface_event_declaration_1 = 1,	// attributes-optional new-optional event type identifier ';'

		};
		#endregion
		#region production markers associated with the syntax rule interface-event-declaration

		// markers associated with production: interface-event-declaration -> attributes-optional new-optional event type identifier ';'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_new_optional,
			m_type,
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-event-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule interface-event-declaration

		//
		// Constructor associated with the following production(s)
		// interface-event-declaration -> attributes-optional new-optional event type identifier ';'

		//

		public interface_event_declaration (attributes_optional p_attributes_optional, new_optional p_new_optional, SyntaxTreeToken p_token, type p_type, identifier p_identifier, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._interface_event_declaration_ID, (uint) production_kind.g_interface_event_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_new_optional = p_new_optional;
			children[2] = m_event = p_token;
			children[3] = m_type = p_type;
			children[4] = m_identifier = p_identifier;
			children[5] = m_semicolon = p_token_1;
		}

		public interface_event_declaration () { }

		// Copy constructor

		public interface_event_declaration (interface_event_declaration p_interface_event_declaration) : base (p_interface_event_declaration.id, p_interface_event_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_event_declaration.appInfo;
			switch ((production_kind) p_interface_event_declaration.kind)
			{
				case production_kind.g_interface_event_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_attributes_optional = (p_interface_event_declaration.m_attributes_optional != null) ? new attributes_optional (p_interface_event_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_new_optional = (p_interface_event_declaration.m_new_optional != null) ? new new_optional (p_interface_event_declaration.m_new_optional) : null) != null) m_new_optional.parent = this;
					if ((children [2] = m_event = (p_interface_event_declaration.m_event != null) ? new SyntaxTreeToken (p_interface_event_declaration.m_event) : null) != null) m_event.parent = this;
					if ((children [3] = m_type = (p_interface_event_declaration.m_type != null) ? new type (p_interface_event_declaration.m_type) : null) != null) m_type.parent = this;
					if ((children [4] = m_identifier = (p_interface_event_declaration.m_identifier != null) ? new identifier (p_interface_event_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [5] = m_semicolon = (p_interface_event_declaration.m_semicolon != null) ? new SyntaxTreeToken (p_interface_event_declaration.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_event_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_event_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_new_optional?.Dispose ();
			m_event?.Dispose ();
			m_type?.Dispose ();
			m_identifier?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-event-declaration

		// Content changing function(s) associated with production(s) of syntax rule interface-event-declaration

		//
		// Content changing function associated with following production(s)
		// interface-event-declaration -> attributes-optional new-optional event type identifier ';'

		//

		public void change(attributes_optional p_attributes_optional, new_optional p_new_optional, SyntaxTreeToken p_token, type p_type, identifier p_identifier, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_event_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_new_optional = p_new_optional;
			children [2] = m_event = p_token;
			children [3] = m_type = p_type;
			children [4] = m_identifier = p_identifier;
			children [5] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-event-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_new_optional != null) && m_new_optional.checkInclusion (element) ||
				(m_event != null) && m_event.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-event-declaration

		//
		// emit production tree node associated with any production of syntax rule interface-event-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_event_declaration_1:
					// emit syntax tree node associated with production
					// interface-event-declaration: attributes-optional new-optional event type identifier ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_new_optional.Emit (depth - 1);
					s += " ";
					s += m_event.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-event-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_event_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_event_declaration_1:
					// emit syntax tree node associated with production
					// interface-event-declaration: attributes-optional new-optional event type identifier ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_new_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "event";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-event-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-event-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_event_declaration.production_kind kind = (interface_event_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_event_declaration.production_kind.g_interface_event_declaration_1:
					// traverse syntax tree node associated with production
					// interface-event-declaration: attributes-optional new-optional event type identifier ';'

						m_attributes_optional.Visit (visitor, appData);
						m_new_optional.Visit (visitor, appData);
						m_event.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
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
			m_event?.reparent (this);
			m_type?.reparent (this);
			m_identifier?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-event-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_new_optional = null;
			m_event = null;
			m_type = null;
			m_identifier = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-event-declaration

		// counter of all nodes associated with syntax rule interface-event-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-event-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_new_optional")] public new_optional m_new_optional { get; private set; }
		[DataMember (Name = "m_event")] public SyntaxTreeToken m_event { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-event-declaration

		// delegate function (callback) prototype associated with syntax rule interface-event-declaration
		public delegate bool interface_event_declaration_Callback (SyntaxTreeCallbackReason reason, interface_event_declaration.production_kind kind, interface_event_declaration p_interface_event_declaration);

		// event associated with syntax rule interface-event-declaration
		public event interface_event_declaration_Callback interface_event_declaration_Event;

		// event trigger associated with syntax rule interface-event-declaration
		public bool Raise_interface_event_declaration_Event (SyntaxTreeCallbackReason reason, interface_event_declaration.production_kind kind, interface_event_declaration p_interface_event_declaration)
		{
			bool? status = interface_event_declaration_Event?.Invoke (reason, kind, p_interface_event_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-event-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule interface-event-declaration
		//

		public void Traverse (interface_event_declaration p_interface_event_declaration)
		{
			if (p_interface_event_declaration.isLocked())
				return;
			p_interface_event_declaration.dolock();
			interface_event_declaration.production_kind kind = (interface_event_declaration.production_kind) p_interface_event_declaration.kind;
			p_interface_event_declaration.turn_reset ();
			if (Raise_interface_event_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_event_declaration))
			switch (kind)
			{
				case interface_event_declaration.production_kind.g_interface_event_declaration_1:
					// traverse syntax tree node associated with production
					// interface-event-declaration: attributes-optional new-optional event type identifier ';'

					if (Raise_interface_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_event_declaration))
						Traverse (p_interface_event_declaration.m_attributes_optional);
					p_interface_event_declaration.turn_inc ();
					if (Raise_interface_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_event_declaration))
						Traverse (p_interface_event_declaration.m_new_optional);
					p_interface_event_declaration.turn_inc ();
					if (Raise_interface_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_event_declaration))
						Traverse (p_interface_event_declaration.m_type);
					p_interface_event_declaration.turn_inc ();
					if (Raise_interface_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_event_declaration))
						Traverse (p_interface_event_declaration.m_identifier);
					p_interface_event_declaration.turn_inc ();
					Raise_interface_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_event_declaration);
				break;
			}
			Raise_interface_event_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_event_declaration);
			p_interface_event_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-event-declaration
		//

		public void TraverseCommon (interface_event_declaration p_interface_event_declaration)
		{
			interface_event_declaration.production_kind kind = (interface_event_declaration.production_kind) p_interface_event_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_event_declaration))
			switch (kind)
			{
				case interface_event_declaration.production_kind.g_interface_event_declaration_1:
					// traverse syntax tree node associated with production
					// interface-event-declaration: attributes-optional new-optional event type identifier ';'

						TraverseCommon (p_interface_event_declaration.m_attributes_optional);
						TraverseCommon (p_interface_event_declaration.m_new_optional);
						TraverseCommon (p_interface_event_declaration.m_event);
						TraverseCommon (p_interface_event_declaration.m_type);
						TraverseCommon (p_interface_event_declaration.m_identifier);
						TraverseCommon (p_interface_event_declaration.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_event_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-event-declaration

		//
		// create syntax tree node associated with production
		// interface-event-declaration: attributes-optional new-optional event type identifier ';'

		//

		public interface_event_declaration interface_event_declaration_1 (attributes_optional p_attributes_optional, new_optional p_new_optional, SyntaxTreeToken p_token, type p_type, identifier p_identifier, SyntaxTreeToken p_token_1)
		{
			interface_event_declaration p_interface_event_declaration_ref = new interface_event_declaration(p_attributes_optional, p_new_optional, p_token, p_type, p_identifier, p_token_1);
			p_attributes_optional.parent = p_interface_event_declaration_ref;
			p_new_optional.parent = p_interface_event_declaration_ref;
			p_token.parent = p_interface_event_declaration_ref;
			p_type.parent = p_interface_event_declaration_ref;
			p_identifier.parent = p_interface_event_declaration_ref;
			p_token_1.parent = p_interface_event_declaration_ref;
			Raise_interface_event_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_event_declaration.production_kind.g_interface_event_declaration_1, p_interface_event_declaration_ref);
			return p_interface_event_declaration_ref;
		}
		#endregion
	};
}
