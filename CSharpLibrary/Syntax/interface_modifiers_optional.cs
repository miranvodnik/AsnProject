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
	// class associated with syntax rule interface-modifiers-optional
	//

	[DataContract]
	public class	interface_modifiers_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-modifiers-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-modifiers-optional
		{
			g_interface_modifiers_optional_1 = 1,	// %empty

			g_interface_modifiers_optional_2 = 2,	// interface-modifiers

		};
		#endregion
		#region production markers associated with the syntax rule interface-modifiers-optional

		// markers associated with production: interface-modifiers-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: interface-modifiers-optional -> interface-modifiers

		public enum production_marker_2 : ushort
		{
			m_interface_modifiers,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-modifiers-optional

		// Constructor declaration(s) associated with production(s) of syntax rule interface-modifiers-optional

		//
		// Constructor associated with the following production(s)
		// interface-modifiers-optional -> %empty

		//

		public interface_modifiers_optional () : base ((uint) ProductionID._interface_modifiers_optional_ID, (uint) production_kind.g_interface_modifiers_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// interface-modifiers-optional -> interface-modifiers

		//

		public interface_modifiers_optional (interface_modifiers p_interface_modifiers) : base ((uint) ProductionID._interface_modifiers_optional_ID, (uint) production_kind.g_interface_modifiers_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_modifiers = p_interface_modifiers;
		}

		// Copy constructor

		public interface_modifiers_optional (interface_modifiers_optional p_interface_modifiers_optional) : base (p_interface_modifiers_optional.id, p_interface_modifiers_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_modifiers_optional.appInfo;
			switch ((production_kind) p_interface_modifiers_optional.kind)
			{
				case production_kind.g_interface_modifiers_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_interface_modifiers_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_modifiers = (p_interface_modifiers_optional.m_interface_modifiers != null) ? new interface_modifiers (p_interface_modifiers_optional.m_interface_modifiers) : null) != null) m_interface_modifiers.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_modifiers_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_modifiers_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_interface_modifiers?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-modifiers-optional

		// Content changing function(s) associated with production(s) of syntax rule interface-modifiers-optional

		//
		// Content changing function associated with following production(s)
		// interface-modifiers-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_modifiers_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interface-modifiers-optional -> interface-modifiers

		//

		public void change(interface_modifiers p_interface_modifiers)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_modifiers_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_modifiers = p_interface_modifiers;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-modifiers-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_interface_modifiers != null) && m_interface_modifiers.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-modifiers-optional

		//
		// emit production tree node associated with any production of syntax rule interface-modifiers-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_modifiers_optional_1:
					// emit syntax tree node associated with production
					// interface-modifiers-optional: %empty

				break;
				case production_kind.g_interface_modifiers_optional_2:
					// emit syntax tree node associated with production
					// interface-modifiers-optional: interface-modifiers

					s += m_interface_modifiers.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-modifiers-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_modifiers_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_modifiers_optional_1:
					// emit syntax tree node associated with production
					// interface-modifiers-optional: %empty

				break;
				case production_kind.g_interface_modifiers_optional_2:
					// emit syntax tree node associated with production
					// interface-modifiers-optional: interface-modifiers

					s += m_interface_modifiers.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-modifiers-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-modifiers-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_modifiers_optional.production_kind kind = (interface_modifiers_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_modifiers_optional.production_kind.g_interface_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// interface-modifiers-optional: %empty

				break;
				case interface_modifiers_optional.production_kind.g_interface_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// interface-modifiers-optional: interface-modifiers

						m_interface_modifiers.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_interface_modifiers?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-modifiers-optional
		//

		public void _init ()
		{
			m_interface_modifiers = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-modifiers-optional

		// counter of all nodes associated with syntax rule interface-modifiers-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-modifiers-optional
		[DataMember (Name = "m_interface_modifiers")] public interface_modifiers m_interface_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-modifiers-optional

		// delegate function (callback) prototype associated with syntax rule interface-modifiers-optional
		public delegate bool interface_modifiers_optional_Callback (SyntaxTreeCallbackReason reason, interface_modifiers_optional.production_kind kind, interface_modifiers_optional p_interface_modifiers_optional);

		// event associated with syntax rule interface-modifiers-optional
		public event interface_modifiers_optional_Callback interface_modifiers_optional_Event;

		// event trigger associated with syntax rule interface-modifiers-optional
		public bool Raise_interface_modifiers_optional_Event (SyntaxTreeCallbackReason reason, interface_modifiers_optional.production_kind kind, interface_modifiers_optional p_interface_modifiers_optional)
		{
			bool? status = interface_modifiers_optional_Event?.Invoke (reason, kind, p_interface_modifiers_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-modifiers-optional
		//
		// traverse syntax tree node associated with any production of syntax rule interface-modifiers-optional
		//

		public void Traverse (interface_modifiers_optional p_interface_modifiers_optional)
		{
			if (p_interface_modifiers_optional.isLocked())
				return;
			p_interface_modifiers_optional.dolock();
			interface_modifiers_optional.production_kind kind = (interface_modifiers_optional.production_kind) p_interface_modifiers_optional.kind;
			p_interface_modifiers_optional.turn_reset ();
			if (Raise_interface_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_modifiers_optional))
			switch (kind)
			{
				case interface_modifiers_optional.production_kind.g_interface_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// interface-modifiers-optional: %empty

				break;
				case interface_modifiers_optional.production_kind.g_interface_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// interface-modifiers-optional: interface-modifiers

					if (Raise_interface_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_modifiers_optional))
						Traverse (p_interface_modifiers_optional.m_interface_modifiers);
					p_interface_modifiers_optional.turn_inc ();
					Raise_interface_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_modifiers_optional);
				break;
			}
			Raise_interface_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_modifiers_optional);
			p_interface_modifiers_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-modifiers-optional
		//

		public void TraverseCommon (interface_modifiers_optional p_interface_modifiers_optional)
		{
			interface_modifiers_optional.production_kind kind = (interface_modifiers_optional.production_kind) p_interface_modifiers_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_modifiers_optional))
			switch (kind)
			{
				case interface_modifiers_optional.production_kind.g_interface_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// interface-modifiers-optional: %empty

				break;
				case interface_modifiers_optional.production_kind.g_interface_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// interface-modifiers-optional: interface-modifiers

						TraverseCommon (p_interface_modifiers_optional.m_interface_modifiers);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_modifiers_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-modifiers-optional

		//
		// create syntax tree node associated with production
		// interface-modifiers-optional: %empty

		//

		public interface_modifiers_optional interface_modifiers_optional_1 ()
		{
			interface_modifiers_optional p_interface_modifiers_optional_ref = new interface_modifiers_optional();
			Raise_interface_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifiers_optional.production_kind.g_interface_modifiers_optional_1, p_interface_modifiers_optional_ref);
			return p_interface_modifiers_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-modifiers-optional: interface-modifiers

		//

		public interface_modifiers_optional interface_modifiers_optional_2 (interface_modifiers p_interface_modifiers)
		{
			interface_modifiers_optional p_interface_modifiers_optional_ref = new interface_modifiers_optional(p_interface_modifiers);
			p_interface_modifiers.parent = p_interface_modifiers_optional_ref;
			Raise_interface_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifiers_optional.production_kind.g_interface_modifiers_optional_2, p_interface_modifiers_optional_ref);
			return p_interface_modifiers_optional_ref;
		}
		#endregion
	};
}
