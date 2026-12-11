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
	// class associated with syntax rule accessor-modifier-optional
	//

	[DataContract]
	public class	accessor_modifier_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule accessor-modifier-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule accessor-modifier-optional
		{
			g_accessor_modifier_optional_1 = 1,	// %empty

			g_accessor_modifier_optional_2 = 2,	// accessor-modifier

		};
		#endregion
		#region production markers associated with the syntax rule accessor-modifier-optional

		// markers associated with production: accessor-modifier-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: accessor-modifier-optional -> accessor-modifier

		public enum production_marker_2 : ushort
		{
			m_accessor_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule accessor-modifier-optional

		// Constructor declaration(s) associated with production(s) of syntax rule accessor-modifier-optional

		//
		// Constructor associated with the following production(s)
		// accessor-modifier-optional -> %empty

		//

		public accessor_modifier_optional () : base ((uint) ProductionID._accessor_modifier_optional_ID, (uint) production_kind.g_accessor_modifier_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// accessor-modifier-optional -> accessor-modifier

		//

		public accessor_modifier_optional (accessor_modifier p_accessor_modifier) : base ((uint) ProductionID._accessor_modifier_optional_ID, (uint) production_kind.g_accessor_modifier_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_accessor_modifier = p_accessor_modifier;
		}

		// Copy constructor

		public accessor_modifier_optional (accessor_modifier_optional p_accessor_modifier_optional) : base (p_accessor_modifier_optional.id, p_accessor_modifier_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_accessor_modifier_optional.appInfo;
			switch ((production_kind) p_accessor_modifier_optional.kind)
			{
				case production_kind.g_accessor_modifier_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_accessor_modifier_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_accessor_modifier = (p_accessor_modifier_optional.m_accessor_modifier != null) ? new accessor_modifier (p_accessor_modifier_optional.m_accessor_modifier) : null) != null) m_accessor_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "accessor_modifier_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new accessor_modifier_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_accessor_modifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule accessor-modifier-optional

		// Content changing function(s) associated with production(s) of syntax rule accessor-modifier-optional

		//
		// Content changing function associated with following production(s)
		// accessor-modifier-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_accessor_modifier_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// accessor-modifier-optional -> accessor-modifier

		//

		public void change(accessor_modifier p_accessor_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_accessor_modifier_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_accessor_modifier = p_accessor_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule accessor-modifier-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_accessor_modifier != null) && m_accessor_modifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule accessor-modifier-optional

		//
		// emit production tree node associated with any production of syntax rule accessor-modifier-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_accessor_modifier_optional_1:
					// emit syntax tree node associated with production
					// accessor-modifier-optional: %empty

				break;
				case production_kind.g_accessor_modifier_optional_2:
					// emit syntax tree node associated with production
					// accessor-modifier-optional: accessor-modifier

					s += m_accessor_modifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule accessor-modifier-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "accessor_modifier_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_accessor_modifier_optional_1:
					// emit syntax tree node associated with production
					// accessor-modifier-optional: %empty

				break;
				case production_kind.g_accessor_modifier_optional_2:
					// emit syntax tree node associated with production
					// accessor-modifier-optional: accessor-modifier

					s += m_accessor_modifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule accessor-modifier-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule accessor-modifier-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			accessor_modifier_optional.production_kind kind = (accessor_modifier_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case accessor_modifier_optional.production_kind.g_accessor_modifier_optional_1:
					// traverse syntax tree node associated with production
					// accessor-modifier-optional: %empty

				break;
				case accessor_modifier_optional.production_kind.g_accessor_modifier_optional_2:
					// traverse syntax tree node associated with production
					// accessor-modifier-optional: accessor-modifier

						m_accessor_modifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_accessor_modifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule accessor-modifier-optional
		//

		public void _init ()
		{
			m_accessor_modifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule accessor-modifier-optional

		// counter of all nodes associated with syntax rule accessor-modifier-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule accessor-modifier-optional
		[DataMember (Name = "m_accessor_modifier")] public accessor_modifier m_accessor_modifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule accessor-modifier-optional

		// delegate function (callback) prototype associated with syntax rule accessor-modifier-optional
		public delegate bool accessor_modifier_optional_Callback (SyntaxTreeCallbackReason reason, accessor_modifier_optional.production_kind kind, accessor_modifier_optional p_accessor_modifier_optional);

		// event associated with syntax rule accessor-modifier-optional
		public event accessor_modifier_optional_Callback accessor_modifier_optional_Event;

		// event trigger associated with syntax rule accessor-modifier-optional
		public bool Raise_accessor_modifier_optional_Event (SyntaxTreeCallbackReason reason, accessor_modifier_optional.production_kind kind, accessor_modifier_optional p_accessor_modifier_optional)
		{
			bool? status = accessor_modifier_optional_Event?.Invoke (reason, kind, p_accessor_modifier_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule accessor-modifier-optional
		//
		// traverse syntax tree node associated with any production of syntax rule accessor-modifier-optional
		//

		public void Traverse (accessor_modifier_optional p_accessor_modifier_optional)
		{
			if (p_accessor_modifier_optional.isLocked())
				return;
			p_accessor_modifier_optional.dolock();
			accessor_modifier_optional.production_kind kind = (accessor_modifier_optional.production_kind) p_accessor_modifier_optional.kind;
			p_accessor_modifier_optional.turn_reset ();
			if (Raise_accessor_modifier_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_accessor_modifier_optional))
			switch (kind)
			{
				case accessor_modifier_optional.production_kind.g_accessor_modifier_optional_1:
					// traverse syntax tree node associated with production
					// accessor-modifier-optional: %empty

				break;
				case accessor_modifier_optional.production_kind.g_accessor_modifier_optional_2:
					// traverse syntax tree node associated with production
					// accessor-modifier-optional: accessor-modifier

					if (Raise_accessor_modifier_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_modifier_optional))
						Traverse (p_accessor_modifier_optional.m_accessor_modifier);
					p_accessor_modifier_optional.turn_inc ();
					Raise_accessor_modifier_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_modifier_optional);
				break;
			}
			Raise_accessor_modifier_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_accessor_modifier_optional);
			p_accessor_modifier_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule accessor-modifier-optional
		//

		public void TraverseCommon (accessor_modifier_optional p_accessor_modifier_optional)
		{
			accessor_modifier_optional.production_kind kind = (accessor_modifier_optional.production_kind) p_accessor_modifier_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_accessor_modifier_optional))
			switch (kind)
			{
				case accessor_modifier_optional.production_kind.g_accessor_modifier_optional_1:
					// traverse syntax tree node associated with production
					// accessor-modifier-optional: %empty

				break;
				case accessor_modifier_optional.production_kind.g_accessor_modifier_optional_2:
					// traverse syntax tree node associated with production
					// accessor-modifier-optional: accessor-modifier

						TraverseCommon (p_accessor_modifier_optional.m_accessor_modifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_accessor_modifier_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule accessor-modifier-optional

		//
		// create syntax tree node associated with production
		// accessor-modifier-optional: %empty

		//

		public accessor_modifier_optional accessor_modifier_optional_1 ()
		{
			accessor_modifier_optional p_accessor_modifier_optional_ref = new accessor_modifier_optional();
			Raise_accessor_modifier_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_modifier_optional.production_kind.g_accessor_modifier_optional_1, p_accessor_modifier_optional_ref);
			return p_accessor_modifier_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-modifier-optional: accessor-modifier

		//

		public accessor_modifier_optional accessor_modifier_optional_2 (accessor_modifier p_accessor_modifier)
		{
			accessor_modifier_optional p_accessor_modifier_optional_ref = new accessor_modifier_optional(p_accessor_modifier);
			p_accessor_modifier.parent = p_accessor_modifier_optional_ref;
			Raise_accessor_modifier_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_modifier_optional.production_kind.g_accessor_modifier_optional_2, p_accessor_modifier_optional_ref);
			return p_accessor_modifier_optional_ref;
		}
		#endregion
	};
}
