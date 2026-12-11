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
	// class associated with syntax rule interface-member-declaration
	//

	[DataContract]
	public class	interface_member_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-member-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-member-declaration
		{
			g_interface_member_declaration_1 = 1,	// interface-method-declaration

			g_interface_member_declaration_2 = 2,	// interface-property-declaration

			g_interface_member_declaration_3 = 3,	// interface-event-declaration

			g_interface_member_declaration_4 = 4,	// interface-indexer-declaration

		};
		#endregion
		#region production markers associated with the syntax rule interface-member-declaration

		// markers associated with production: interface-member-declaration -> interface-method-declaration

		public enum production_marker_1 : ushort
		{
			m_interface_method_declaration,
			final
		};

		// markers associated with production: interface-member-declaration -> interface-property-declaration

		public enum production_marker_2 : ushort
		{
			m_interface_property_declaration,
			final
		};

		// markers associated with production: interface-member-declaration -> interface-event-declaration

		public enum production_marker_3 : ushort
		{
			m_interface_event_declaration,
			final
		};

		// markers associated with production: interface-member-declaration -> interface-indexer-declaration

		public enum production_marker_4 : ushort
		{
			m_interface_indexer_declaration,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-member-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule interface-member-declaration

		//
		// Constructor associated with the following production(s)
		// interface-member-declaration -> interface-method-declaration

		//

		public interface_member_declaration (interface_method_declaration p_interface_method_declaration) : base ((uint) ProductionID._interface_member_declaration_ID, (uint) production_kind.g_interface_member_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_method_declaration = p_interface_method_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// interface-member-declaration -> interface-property-declaration

		//

		public interface_member_declaration (interface_property_declaration p_interface_property_declaration) : base ((uint) ProductionID._interface_member_declaration_ID, (uint) production_kind.g_interface_member_declaration_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_property_declaration = p_interface_property_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// interface-member-declaration -> interface-event-declaration

		//

		public interface_member_declaration (interface_event_declaration p_interface_event_declaration) : base ((uint) ProductionID._interface_member_declaration_ID, (uint) production_kind.g_interface_member_declaration_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_event_declaration = p_interface_event_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// interface-member-declaration -> interface-indexer-declaration

		//

		public interface_member_declaration (interface_indexer_declaration p_interface_indexer_declaration) : base ((uint) ProductionID._interface_member_declaration_ID, (uint) production_kind.g_interface_member_declaration_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_indexer_declaration = p_interface_indexer_declaration;
		}

		public interface_member_declaration () { }

		// Copy constructor

		public interface_member_declaration (interface_member_declaration p_interface_member_declaration) : base (p_interface_member_declaration.id, p_interface_member_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_member_declaration.appInfo;
			switch ((production_kind) p_interface_member_declaration.kind)
			{
				case production_kind.g_interface_member_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_method_declaration = (p_interface_member_declaration.m_interface_method_declaration != null) ? new interface_method_declaration (p_interface_member_declaration.m_interface_method_declaration) : null) != null) m_interface_method_declaration.parent = this;
					break;
				case production_kind.g_interface_member_declaration_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_property_declaration = (p_interface_member_declaration.m_interface_property_declaration != null) ? new interface_property_declaration (p_interface_member_declaration.m_interface_property_declaration) : null) != null) m_interface_property_declaration.parent = this;
					break;
				case production_kind.g_interface_member_declaration_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_event_declaration = (p_interface_member_declaration.m_interface_event_declaration != null) ? new interface_event_declaration (p_interface_member_declaration.m_interface_event_declaration) : null) != null) m_interface_event_declaration.parent = this;
					break;
				case production_kind.g_interface_member_declaration_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_indexer_declaration = (p_interface_member_declaration.m_interface_indexer_declaration != null) ? new interface_indexer_declaration (p_interface_member_declaration.m_interface_indexer_declaration) : null) != null) m_interface_indexer_declaration.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_member_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_member_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_interface_method_declaration?.Dispose ();
			m_interface_property_declaration?.Dispose ();
			m_interface_event_declaration?.Dispose ();
			m_interface_indexer_declaration?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-member-declaration

		// Content changing function(s) associated with production(s) of syntax rule interface-member-declaration

		//
		// Content changing function associated with following production(s)
		// interface-member-declaration -> interface-method-declaration

		//

		public void change(interface_method_declaration p_interface_method_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_member_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_method_declaration = p_interface_method_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interface-member-declaration -> interface-property-declaration

		//

		public void change(interface_property_declaration p_interface_property_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_member_declaration_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_property_declaration = p_interface_property_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interface-member-declaration -> interface-event-declaration

		//

		public void change(interface_event_declaration p_interface_event_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_member_declaration_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_event_declaration = p_interface_event_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interface-member-declaration -> interface-indexer-declaration

		//

		public void change(interface_indexer_declaration p_interface_indexer_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_member_declaration_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_indexer_declaration = p_interface_indexer_declaration;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-member-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_interface_method_declaration != null) && m_interface_method_declaration.checkInclusion (element) ||
				(m_interface_property_declaration != null) && m_interface_property_declaration.checkInclusion (element) ||
				(m_interface_event_declaration != null) && m_interface_event_declaration.checkInclusion (element) ||
				(m_interface_indexer_declaration != null) && m_interface_indexer_declaration.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-member-declaration

		//
		// emit production tree node associated with any production of syntax rule interface-member-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_member_declaration_1:
					// emit syntax tree node associated with production
					// interface-member-declaration: interface-method-declaration

					s += m_interface_method_declaration.Emit (depth - 1);
				break;
				case production_kind.g_interface_member_declaration_2:
					// emit syntax tree node associated with production
					// interface-member-declaration: interface-property-declaration

					s += m_interface_property_declaration.Emit (depth - 1);
				break;
				case production_kind.g_interface_member_declaration_3:
					// emit syntax tree node associated with production
					// interface-member-declaration: interface-event-declaration

					s += m_interface_event_declaration.Emit (depth - 1);
				break;
				case production_kind.g_interface_member_declaration_4:
					// emit syntax tree node associated with production
					// interface-member-declaration: interface-indexer-declaration

					s += m_interface_indexer_declaration.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-member-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_member_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_member_declaration_1:
					// emit syntax tree node associated with production
					// interface-member-declaration: interface-method-declaration

					s += m_interface_method_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_interface_member_declaration_2:
					// emit syntax tree node associated with production
					// interface-member-declaration: interface-property-declaration

					s += m_interface_property_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_interface_member_declaration_3:
					// emit syntax tree node associated with production
					// interface-member-declaration: interface-event-declaration

					s += m_interface_event_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_interface_member_declaration_4:
					// emit syntax tree node associated with production
					// interface-member-declaration: interface-indexer-declaration

					s += m_interface_indexer_declaration.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-member-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-member-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_member_declaration.production_kind kind = (interface_member_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_member_declaration.production_kind.g_interface_member_declaration_1:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-method-declaration

						m_interface_method_declaration.Visit (visitor, appData);
				break;
				case interface_member_declaration.production_kind.g_interface_member_declaration_2:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-property-declaration

						m_interface_property_declaration.Visit (visitor, appData);
				break;
				case interface_member_declaration.production_kind.g_interface_member_declaration_3:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-event-declaration

						m_interface_event_declaration.Visit (visitor, appData);
				break;
				case interface_member_declaration.production_kind.g_interface_member_declaration_4:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-indexer-declaration

						m_interface_indexer_declaration.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_interface_method_declaration?.reparent (this);
			m_interface_property_declaration?.reparent (this);
			m_interface_event_declaration?.reparent (this);
			m_interface_indexer_declaration?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-member-declaration
		//

		public void _init ()
		{
			m_interface_method_declaration = null;
			m_interface_property_declaration = null;
			m_interface_event_declaration = null;
			m_interface_indexer_declaration = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-member-declaration

		// counter of all nodes associated with syntax rule interface-member-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-member-declaration
		[DataMember (Name = "m_interface_method_declaration")] public interface_method_declaration m_interface_method_declaration { get; private set; }
		[DataMember (Name = "m_interface_property_declaration")] public interface_property_declaration m_interface_property_declaration { get; private set; }
		[DataMember (Name = "m_interface_event_declaration")] public interface_event_declaration m_interface_event_declaration { get; private set; }
		[DataMember (Name = "m_interface_indexer_declaration")] public interface_indexer_declaration m_interface_indexer_declaration { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-member-declaration

		// delegate function (callback) prototype associated with syntax rule interface-member-declaration
		public delegate bool interface_member_declaration_Callback (SyntaxTreeCallbackReason reason, interface_member_declaration.production_kind kind, interface_member_declaration p_interface_member_declaration);

		// event associated with syntax rule interface-member-declaration
		public event interface_member_declaration_Callback interface_member_declaration_Event;

		// event trigger associated with syntax rule interface-member-declaration
		public bool Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason reason, interface_member_declaration.production_kind kind, interface_member_declaration p_interface_member_declaration)
		{
			bool? status = interface_member_declaration_Event?.Invoke (reason, kind, p_interface_member_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-member-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule interface-member-declaration
		//

		public void Traverse (interface_member_declaration p_interface_member_declaration)
		{
			if (p_interface_member_declaration.isLocked())
				return;
			p_interface_member_declaration.dolock();
			interface_member_declaration.production_kind kind = (interface_member_declaration.production_kind) p_interface_member_declaration.kind;
			p_interface_member_declaration.turn_reset ();
			if (Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_member_declaration))
			switch (kind)
			{
				case interface_member_declaration.production_kind.g_interface_member_declaration_1:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-method-declaration

					if (Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_member_declaration))
						Traverse (p_interface_member_declaration.m_interface_method_declaration);
					p_interface_member_declaration.turn_inc ();
					Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_member_declaration);
				break;
				case interface_member_declaration.production_kind.g_interface_member_declaration_2:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-property-declaration

					if (Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_member_declaration))
						Traverse (p_interface_member_declaration.m_interface_property_declaration);
					p_interface_member_declaration.turn_inc ();
					Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_member_declaration);
				break;
				case interface_member_declaration.production_kind.g_interface_member_declaration_3:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-event-declaration

					if (Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_member_declaration))
						Traverse (p_interface_member_declaration.m_interface_event_declaration);
					p_interface_member_declaration.turn_inc ();
					Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_member_declaration);
				break;
				case interface_member_declaration.production_kind.g_interface_member_declaration_4:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-indexer-declaration

					if (Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_member_declaration))
						Traverse (p_interface_member_declaration.m_interface_indexer_declaration);
					p_interface_member_declaration.turn_inc ();
					Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_member_declaration);
				break;
			}
			Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_member_declaration);
			p_interface_member_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-member-declaration
		//

		public void TraverseCommon (interface_member_declaration p_interface_member_declaration)
		{
			interface_member_declaration.production_kind kind = (interface_member_declaration.production_kind) p_interface_member_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_member_declaration))
			switch (kind)
			{
				case interface_member_declaration.production_kind.g_interface_member_declaration_1:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-method-declaration

						TraverseCommon (p_interface_member_declaration.m_interface_method_declaration);
				break;
				case interface_member_declaration.production_kind.g_interface_member_declaration_2:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-property-declaration

						TraverseCommon (p_interface_member_declaration.m_interface_property_declaration);
				break;
				case interface_member_declaration.production_kind.g_interface_member_declaration_3:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-event-declaration

						TraverseCommon (p_interface_member_declaration.m_interface_event_declaration);
				break;
				case interface_member_declaration.production_kind.g_interface_member_declaration_4:
					// traverse syntax tree node associated with production
					// interface-member-declaration: interface-indexer-declaration

						TraverseCommon (p_interface_member_declaration.m_interface_indexer_declaration);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_member_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-member-declaration

		//
		// create syntax tree node associated with production
		// interface-member-declaration: interface-method-declaration

		//

		public interface_member_declaration interface_member_declaration_1 (interface_method_declaration p_interface_method_declaration)
		{
			interface_member_declaration p_interface_member_declaration_ref = new interface_member_declaration(p_interface_method_declaration);
			p_interface_method_declaration.parent = p_interface_member_declaration_ref;
			Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_member_declaration.production_kind.g_interface_member_declaration_1, p_interface_member_declaration_ref);
			return p_interface_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-member-declaration: interface-property-declaration

		//

		public interface_member_declaration interface_member_declaration_2 (interface_property_declaration p_interface_property_declaration)
		{
			interface_member_declaration p_interface_member_declaration_ref = new interface_member_declaration(p_interface_property_declaration);
			p_interface_property_declaration.parent = p_interface_member_declaration_ref;
			Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_member_declaration.production_kind.g_interface_member_declaration_2, p_interface_member_declaration_ref);
			return p_interface_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-member-declaration: interface-event-declaration

		//

		public interface_member_declaration interface_member_declaration_3 (interface_event_declaration p_interface_event_declaration)
		{
			interface_member_declaration p_interface_member_declaration_ref = new interface_member_declaration(p_interface_event_declaration);
			p_interface_event_declaration.parent = p_interface_member_declaration_ref;
			Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_member_declaration.production_kind.g_interface_member_declaration_3, p_interface_member_declaration_ref);
			return p_interface_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-member-declaration: interface-indexer-declaration

		//

		public interface_member_declaration interface_member_declaration_4 (interface_indexer_declaration p_interface_indexer_declaration)
		{
			interface_member_declaration p_interface_member_declaration_ref = new interface_member_declaration(p_interface_indexer_declaration);
			p_interface_indexer_declaration.parent = p_interface_member_declaration_ref;
			Raise_interface_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_member_declaration.production_kind.g_interface_member_declaration_4, p_interface_member_declaration_ref);
			return p_interface_member_declaration_ref;
		}
		#endregion
	};
}
