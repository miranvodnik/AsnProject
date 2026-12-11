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
	// class associated with syntax rule interface-base-optional
	//

	[DataContract]
	public class	interface_base_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-base-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-base-optional
		{
			g_interface_base_optional_1 = 1,	// %empty

			g_interface_base_optional_2 = 2,	// interface-base

		};
		#endregion
		#region production markers associated with the syntax rule interface-base-optional

		// markers associated with production: interface-base-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: interface-base-optional -> interface-base

		public enum production_marker_2 : ushort
		{
			m_interface_base,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-base-optional

		// Constructor declaration(s) associated with production(s) of syntax rule interface-base-optional

		//
		// Constructor associated with the following production(s)
		// interface-base-optional -> %empty

		//

		public interface_base_optional () : base ((uint) ProductionID._interface_base_optional_ID, (uint) production_kind.g_interface_base_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// interface-base-optional -> interface-base

		//

		public interface_base_optional (interface_base p_interface_base) : base ((uint) ProductionID._interface_base_optional_ID, (uint) production_kind.g_interface_base_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_base = p_interface_base;
		}

		// Copy constructor

		public interface_base_optional (interface_base_optional p_interface_base_optional) : base (p_interface_base_optional.id, p_interface_base_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_base_optional.appInfo;
			switch ((production_kind) p_interface_base_optional.kind)
			{
				case production_kind.g_interface_base_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_interface_base_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_base = (p_interface_base_optional.m_interface_base != null) ? new interface_base (p_interface_base_optional.m_interface_base) : null) != null) m_interface_base.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_base_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_base_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_interface_base?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-base-optional

		// Content changing function(s) associated with production(s) of syntax rule interface-base-optional

		//
		// Content changing function associated with following production(s)
		// interface-base-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_base_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interface-base-optional -> interface-base

		//

		public void change(interface_base p_interface_base)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_base_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_base = p_interface_base;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-base-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_interface_base != null) && m_interface_base.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-base-optional

		//
		// emit production tree node associated with any production of syntax rule interface-base-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_base_optional_1:
					// emit syntax tree node associated with production
					// interface-base-optional: %empty

				break;
				case production_kind.g_interface_base_optional_2:
					// emit syntax tree node associated with production
					// interface-base-optional: interface-base

					s += m_interface_base.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-base-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_base_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_base_optional_1:
					// emit syntax tree node associated with production
					// interface-base-optional: %empty

				break;
				case production_kind.g_interface_base_optional_2:
					// emit syntax tree node associated with production
					// interface-base-optional: interface-base

					s += m_interface_base.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-base-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-base-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_base_optional.production_kind kind = (interface_base_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_base_optional.production_kind.g_interface_base_optional_1:
					// traverse syntax tree node associated with production
					// interface-base-optional: %empty

				break;
				case interface_base_optional.production_kind.g_interface_base_optional_2:
					// traverse syntax tree node associated with production
					// interface-base-optional: interface-base

						m_interface_base.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_interface_base?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-base-optional
		//

		public void _init ()
		{
			m_interface_base = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-base-optional

		// counter of all nodes associated with syntax rule interface-base-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-base-optional
		[DataMember (Name = "m_interface_base")] public interface_base m_interface_base { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-base-optional

		// delegate function (callback) prototype associated with syntax rule interface-base-optional
		public delegate bool interface_base_optional_Callback (SyntaxTreeCallbackReason reason, interface_base_optional.production_kind kind, interface_base_optional p_interface_base_optional);

		// event associated with syntax rule interface-base-optional
		public event interface_base_optional_Callback interface_base_optional_Event;

		// event trigger associated with syntax rule interface-base-optional
		public bool Raise_interface_base_optional_Event (SyntaxTreeCallbackReason reason, interface_base_optional.production_kind kind, interface_base_optional p_interface_base_optional)
		{
			bool? status = interface_base_optional_Event?.Invoke (reason, kind, p_interface_base_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-base-optional
		//
		// traverse syntax tree node associated with any production of syntax rule interface-base-optional
		//

		public void Traverse (interface_base_optional p_interface_base_optional)
		{
			if (p_interface_base_optional.isLocked())
				return;
			p_interface_base_optional.dolock();
			interface_base_optional.production_kind kind = (interface_base_optional.production_kind) p_interface_base_optional.kind;
			p_interface_base_optional.turn_reset ();
			if (Raise_interface_base_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_base_optional))
			switch (kind)
			{
				case interface_base_optional.production_kind.g_interface_base_optional_1:
					// traverse syntax tree node associated with production
					// interface-base-optional: %empty

				break;
				case interface_base_optional.production_kind.g_interface_base_optional_2:
					// traverse syntax tree node associated with production
					// interface-base-optional: interface-base

					if (Raise_interface_base_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_base_optional))
						Traverse (p_interface_base_optional.m_interface_base);
					p_interface_base_optional.turn_inc ();
					Raise_interface_base_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_base_optional);
				break;
			}
			Raise_interface_base_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_base_optional);
			p_interface_base_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-base-optional
		//

		public void TraverseCommon (interface_base_optional p_interface_base_optional)
		{
			interface_base_optional.production_kind kind = (interface_base_optional.production_kind) p_interface_base_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_base_optional))
			switch (kind)
			{
				case interface_base_optional.production_kind.g_interface_base_optional_1:
					// traverse syntax tree node associated with production
					// interface-base-optional: %empty

				break;
				case interface_base_optional.production_kind.g_interface_base_optional_2:
					// traverse syntax tree node associated with production
					// interface-base-optional: interface-base

						TraverseCommon (p_interface_base_optional.m_interface_base);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_base_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-base-optional

		//
		// create syntax tree node associated with production
		// interface-base-optional: %empty

		//

		public interface_base_optional interface_base_optional_1 ()
		{
			interface_base_optional p_interface_base_optional_ref = new interface_base_optional();
			Raise_interface_base_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_base_optional.production_kind.g_interface_base_optional_1, p_interface_base_optional_ref);
			return p_interface_base_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-base-optional: interface-base

		//

		public interface_base_optional interface_base_optional_2 (interface_base p_interface_base)
		{
			interface_base_optional p_interface_base_optional_ref = new interface_base_optional(p_interface_base);
			p_interface_base.parent = p_interface_base_optional_ref;
			Raise_interface_base_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_base_optional.production_kind.g_interface_base_optional_2, p_interface_base_optional_ref);
			return p_interface_base_optional_ref;
		}
		#endregion
	};
}
