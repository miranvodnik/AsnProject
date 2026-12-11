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
	// class associated with syntax rule deconstruction-element
	//

	[DataContract]
	public class	deconstruction_element : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule deconstruction-element
		public enum production_kind : ushort	// enumerated production(s) of syntax rule deconstruction-element
		{
			g_deconstruction_element_1 = 1,	// deconstruction-tuple

			g_deconstruction_element_2 = 2,	// identifier

		};
		#endregion
		#region production markers associated with the syntax rule deconstruction-element

		// markers associated with production: deconstruction-element -> deconstruction-tuple

		public enum production_marker_1 : ushort
		{
			m_deconstruction_tuple,
			final
		};

		// markers associated with production: deconstruction-element -> identifier

		public enum production_marker_2 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule deconstruction-element

		// Constructor declaration(s) associated with production(s) of syntax rule deconstruction-element

		//
		// Constructor associated with the following production(s)
		// deconstruction-element -> deconstruction-tuple

		//

		public deconstruction_element (deconstruction_tuple p_deconstruction_tuple) : base ((uint) ProductionID._deconstruction_element_ID, (uint) production_kind.g_deconstruction_element_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_deconstruction_tuple = p_deconstruction_tuple;
		}

		//
		// Constructor associated with the following production(s)
		// deconstruction-element -> identifier

		//

		public deconstruction_element (identifier p_identifier) : base ((uint) ProductionID._deconstruction_element_ID, (uint) production_kind.g_deconstruction_element_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_identifier = p_identifier;
		}

		public deconstruction_element () { }

		// Copy constructor

		public deconstruction_element (deconstruction_element p_deconstruction_element) : base (p_deconstruction_element.id, p_deconstruction_element.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_deconstruction_element.appInfo;
			switch ((production_kind) p_deconstruction_element.kind)
			{
				case production_kind.g_deconstruction_element_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_deconstruction_tuple = (p_deconstruction_element.m_deconstruction_tuple != null) ? new deconstruction_tuple (p_deconstruction_element.m_deconstruction_tuple) : null) != null) m_deconstruction_tuple.parent = this;
					break;
				case production_kind.g_deconstruction_element_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_identifier = (p_deconstruction_element.m_identifier != null) ? new identifier (p_deconstruction_element.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "deconstruction_element" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new deconstruction_element (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_deconstruction_tuple?.Dispose ();
			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule deconstruction-element

		// Content changing function(s) associated with production(s) of syntax rule deconstruction-element

		//
		// Content changing function associated with following production(s)
		// deconstruction-element -> deconstruction-tuple

		//

		public void change(deconstruction_tuple p_deconstruction_tuple)
		{
			_init ();
			this.kind = (uint) production_kind.g_deconstruction_element_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_deconstruction_tuple = p_deconstruction_tuple;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// deconstruction-element -> identifier

		//

		public void change(identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_deconstruction_element_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule deconstruction-element
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_deconstruction_tuple != null) && m_deconstruction_tuple.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule deconstruction-element

		//
		// emit production tree node associated with any production of syntax rule deconstruction-element
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_deconstruction_element_1:
					// emit syntax tree node associated with production
					// deconstruction-element: deconstruction-tuple

					s += m_deconstruction_tuple.Emit (depth - 1);
				break;
				case production_kind.g_deconstruction_element_2:
					// emit syntax tree node associated with production
					// deconstruction-element: identifier

					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule deconstruction-element
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "deconstruction_element (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_deconstruction_element_1:
					// emit syntax tree node associated with production
					// deconstruction-element: deconstruction-tuple

					s += m_deconstruction_tuple.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_deconstruction_element_2:
					// emit syntax tree node associated with production
					// deconstruction-element: identifier

					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule deconstruction-element

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-element with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			deconstruction_element.production_kind kind = (deconstruction_element.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case deconstruction_element.production_kind.g_deconstruction_element_1:
					// traverse syntax tree node associated with production
					// deconstruction-element: deconstruction-tuple

						m_deconstruction_tuple.Visit (visitor, appData);
				break;
				case deconstruction_element.production_kind.g_deconstruction_element_2:
					// traverse syntax tree node associated with production
					// deconstruction-element: identifier

						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_deconstruction_tuple?.reparent (this);
			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule deconstruction-element
		//

		public void _init ()
		{
			m_deconstruction_tuple = null;
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule deconstruction-element

		// counter of all nodes associated with syntax rule deconstruction-element
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule deconstruction-element
		[DataMember (Name = "m_deconstruction_tuple")] public deconstruction_tuple m_deconstruction_tuple { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule deconstruction-element

		// delegate function (callback) prototype associated with syntax rule deconstruction-element
		public delegate bool deconstruction_element_Callback (SyntaxTreeCallbackReason reason, deconstruction_element.production_kind kind, deconstruction_element p_deconstruction_element);

		// event associated with syntax rule deconstruction-element
		public event deconstruction_element_Callback deconstruction_element_Event;

		// event trigger associated with syntax rule deconstruction-element
		public bool Raise_deconstruction_element_Event (SyntaxTreeCallbackReason reason, deconstruction_element.production_kind kind, deconstruction_element p_deconstruction_element)
		{
			bool? status = deconstruction_element_Event?.Invoke (reason, kind, p_deconstruction_element);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule deconstruction-element
		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-element
		//

		public void Traverse (deconstruction_element p_deconstruction_element)
		{
			if (p_deconstruction_element.isLocked())
				return;
			p_deconstruction_element.dolock();
			deconstruction_element.production_kind kind = (deconstruction_element.production_kind) p_deconstruction_element.kind;
			p_deconstruction_element.turn_reset ();
			if (Raise_deconstruction_element_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_deconstruction_element))
			switch (kind)
			{
				case deconstruction_element.production_kind.g_deconstruction_element_1:
					// traverse syntax tree node associated with production
					// deconstruction-element: deconstruction-tuple

					if (Raise_deconstruction_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_deconstruction_element))
						Traverse (p_deconstruction_element.m_deconstruction_tuple);
					p_deconstruction_element.turn_inc ();
					Raise_deconstruction_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_deconstruction_element);
				break;
				case deconstruction_element.production_kind.g_deconstruction_element_2:
					// traverse syntax tree node associated with production
					// deconstruction-element: identifier

					if (Raise_deconstruction_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_deconstruction_element))
						Traverse (p_deconstruction_element.m_identifier);
					p_deconstruction_element.turn_inc ();
					Raise_deconstruction_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_deconstruction_element);
				break;
			}
			Raise_deconstruction_element_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_deconstruction_element);
			p_deconstruction_element.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule deconstruction-element
		//

		public void TraverseCommon (deconstruction_element p_deconstruction_element)
		{
			deconstruction_element.production_kind kind = (deconstruction_element.production_kind) p_deconstruction_element.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_deconstruction_element))
			switch (kind)
			{
				case deconstruction_element.production_kind.g_deconstruction_element_1:
					// traverse syntax tree node associated with production
					// deconstruction-element: deconstruction-tuple

						TraverseCommon (p_deconstruction_element.m_deconstruction_tuple);
				break;
				case deconstruction_element.production_kind.g_deconstruction_element_2:
					// traverse syntax tree node associated with production
					// deconstruction-element: identifier

						TraverseCommon (p_deconstruction_element.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_deconstruction_element);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule deconstruction-element

		//
		// create syntax tree node associated with production
		// deconstruction-element: deconstruction-tuple

		//

		public deconstruction_element deconstruction_element_1 (deconstruction_tuple p_deconstruction_tuple)
		{
			deconstruction_element p_deconstruction_element_ref = new deconstruction_element(p_deconstruction_tuple);
			p_deconstruction_tuple.parent = p_deconstruction_element_ref;
			Raise_deconstruction_element_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, deconstruction_element.production_kind.g_deconstruction_element_1, p_deconstruction_element_ref);
			return p_deconstruction_element_ref;
		}

		//
		// create syntax tree node associated with production
		// deconstruction-element: identifier

		//

		public deconstruction_element deconstruction_element_2 (identifier p_identifier)
		{
			deconstruction_element p_deconstruction_element_ref = new deconstruction_element(p_identifier);
			p_identifier.parent = p_deconstruction_element_ref;
			Raise_deconstruction_element_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, deconstruction_element.production_kind.g_deconstruction_element_2, p_deconstruction_element_ref);
			return p_deconstruction_element_ref;
		}
		#endregion
	};
}
