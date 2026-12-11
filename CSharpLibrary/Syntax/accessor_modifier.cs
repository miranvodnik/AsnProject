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
	// class associated with syntax rule accessor-modifier
	//

	[DataContract]
	public class	accessor_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule accessor-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule accessor-modifier
		{
			g_accessor_modifier_1 = 1,	// protected

			g_accessor_modifier_2 = 2,	// internal

			g_accessor_modifier_3 = 3,	// private

			g_accessor_modifier_4 = 4,	// protected internal

			g_accessor_modifier_5 = 5,	// internal protected

			g_accessor_modifier_6 = 6,	// protected private

			g_accessor_modifier_7 = 7,	// private protected

		};
		#endregion
		#region production markers associated with the syntax rule accessor-modifier

		// markers associated with production: accessor-modifier -> protected

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: accessor-modifier -> internal

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: accessor-modifier -> private

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: accessor-modifier -> protected internal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: accessor-modifier -> internal protected

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: accessor-modifier -> protected private

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: accessor-modifier -> private protected

		public enum production_marker_7 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule accessor-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule accessor-modifier

		//
		// Constructor associated with the following production(s)
		// accessor-modifier -> protected

		// accessor-modifier -> internal

		// accessor-modifier -> private

		//

		public accessor_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._accessor_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_accessor_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_protected = p_token;
				break;
			case production_kind.g_accessor_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_internal = p_token;
				break;
			case production_kind.g_accessor_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_private = p_token;
				break;
			default:
				{
					string[] args = new string[] { "accessor_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// accessor-modifier -> protected internal

		// accessor-modifier -> internal protected

		// accessor-modifier -> protected private

		// accessor-modifier -> private protected

		//

		public accessor_modifier (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, int kind) : base ((uint) ProductionID._accessor_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_accessor_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_protected = p_token;
				children[1] = m_internal = p_token_1;
				break;
			case production_kind.g_accessor_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_internal = p_token;
				children[1] = m_protected = p_token_1;
				break;
			case production_kind.g_accessor_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_protected = p_token;
				children[1] = m_private = p_token_1;
				break;
			case production_kind.g_accessor_modifier_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_private = p_token;
				children[1] = m_protected = p_token_1;
				break;
			default:
				{
					string[] args = new string[] { "accessor_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public accessor_modifier () { }

		// Copy constructor

		public accessor_modifier (accessor_modifier p_accessor_modifier) : base (p_accessor_modifier.id, p_accessor_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_accessor_modifier.appInfo;
			switch ((production_kind) p_accessor_modifier.kind)
			{
				case production_kind.g_accessor_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_protected = (p_accessor_modifier.m_protected != null) ? new SyntaxTreeToken (p_accessor_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_accessor_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_internal = (p_accessor_modifier.m_internal != null) ? new SyntaxTreeToken (p_accessor_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_accessor_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_private = (p_accessor_modifier.m_private != null) ? new SyntaxTreeToken (p_accessor_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				case production_kind.g_accessor_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_protected = (p_accessor_modifier.m_protected != null) ? new SyntaxTreeToken (p_accessor_modifier.m_protected) : null) != null) m_protected.parent = this;
					if ((children [1] = m_internal = (p_accessor_modifier.m_internal != null) ? new SyntaxTreeToken (p_accessor_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_accessor_modifier_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_internal = (p_accessor_modifier.m_internal != null) ? new SyntaxTreeToken (p_accessor_modifier.m_internal) : null) != null) m_internal.parent = this;
					if ((children [1] = m_protected = (p_accessor_modifier.m_protected != null) ? new SyntaxTreeToken (p_accessor_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_accessor_modifier_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_protected = (p_accessor_modifier.m_protected != null) ? new SyntaxTreeToken (p_accessor_modifier.m_protected) : null) != null) m_protected.parent = this;
					if ((children [1] = m_private = (p_accessor_modifier.m_private != null) ? new SyntaxTreeToken (p_accessor_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				case production_kind.g_accessor_modifier_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_private = (p_accessor_modifier.m_private != null) ? new SyntaxTreeToken (p_accessor_modifier.m_private) : null) != null) m_private.parent = this;
					if ((children [1] = m_protected = (p_accessor_modifier.m_protected != null) ? new SyntaxTreeToken (p_accessor_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "accessor_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new accessor_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_protected?.Dispose ();
			m_internal?.Dispose ();
			m_private?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule accessor-modifier

		// Content changing function(s) associated with production(s) of syntax rule accessor-modifier

		//
		// Content changing function associated with following production(s)
		// accessor-modifier -> protected

		// accessor-modifier -> internal

		// accessor-modifier -> private

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_accessor_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_protected = p_token;
				break;
			case production_kind.g_accessor_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_internal = p_token;
				break;
			case production_kind.g_accessor_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_private = p_token;
				break;
			default:
				{
					string[] args = new string[] { "accessor_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// accessor-modifier -> protected internal

		// accessor-modifier -> internal protected

		// accessor-modifier -> protected private

		// accessor-modifier -> private protected

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_accessor_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_protected = p_token;
				children [1] = m_internal = p_token_1;
				break;
			case production_kind.g_accessor_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_internal = p_token;
				children [1] = m_protected = p_token_1;
				break;
			case production_kind.g_accessor_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_protected = p_token;
				children [1] = m_private = p_token_1;
				break;
			case production_kind.g_accessor_modifier_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_private = p_token;
				children [1] = m_protected = p_token_1;
				break;
			default:
				{
					string[] args = new string[] { "accessor_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule accessor-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_protected != null) && m_protected.checkInclusion (element) ||
				(m_internal != null) && m_internal.checkInclusion (element) ||
				(m_private != null) && m_private.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule accessor-modifier

		//
		// emit production tree node associated with any production of syntax rule accessor-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_accessor_modifier_1:
					// emit syntax tree node associated with production
					// accessor-modifier: protected

					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_accessor_modifier_2:
					// emit syntax tree node associated with production
					// accessor-modifier: internal

					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_accessor_modifier_3:
					// emit syntax tree node associated with production
					// accessor-modifier: private

					s += m_private.Emit (depth - 1);
				break;
				case production_kind.g_accessor_modifier_4:
					// emit syntax tree node associated with production
					// accessor-modifier: protected internal

					s += m_protected.Emit (depth - 1);
					s += " ";
					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_accessor_modifier_5:
					// emit syntax tree node associated with production
					// accessor-modifier: internal protected

					s += m_internal.Emit (depth - 1);
					s += " ";
					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_accessor_modifier_6:
					// emit syntax tree node associated with production
					// accessor-modifier: protected private

					s += m_protected.Emit (depth - 1);
					s += " ";
					s += m_private.Emit (depth - 1);
				break;
				case production_kind.g_accessor_modifier_7:
					// emit syntax tree node associated with production
					// accessor-modifier: private protected

					s += m_private.Emit (depth - 1);
					s += " ";
					s += m_protected.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule accessor-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "accessor_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_accessor_modifier_1:
					// emit syntax tree node associated with production
					// accessor-modifier: protected

					s += "protected";
				break;
				case production_kind.g_accessor_modifier_2:
					// emit syntax tree node associated with production
					// accessor-modifier: internal

					s += "internal";
				break;
				case production_kind.g_accessor_modifier_3:
					// emit syntax tree node associated with production
					// accessor-modifier: private

					s += "private";
				break;
				case production_kind.g_accessor_modifier_4:
					// emit syntax tree node associated with production
					// accessor-modifier: protected internal

					s += "protected";
					s += ' ';
					s += "internal";
				break;
				case production_kind.g_accessor_modifier_5:
					// emit syntax tree node associated with production
					// accessor-modifier: internal protected

					s += "internal";
					s += ' ';
					s += "protected";
				break;
				case production_kind.g_accessor_modifier_6:
					// emit syntax tree node associated with production
					// accessor-modifier: protected private

					s += "protected";
					s += ' ';
					s += "private";
				break;
				case production_kind.g_accessor_modifier_7:
					// emit syntax tree node associated with production
					// accessor-modifier: private protected

					s += "private";
					s += ' ';
					s += "protected";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule accessor-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule accessor-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			accessor_modifier.production_kind kind = (accessor_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case accessor_modifier.production_kind.g_accessor_modifier_1:
					// traverse syntax tree node associated with production
					// accessor-modifier: protected

						m_protected.Visit (visitor, appData);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_2:
					// traverse syntax tree node associated with production
					// accessor-modifier: internal

						m_internal.Visit (visitor, appData);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_3:
					// traverse syntax tree node associated with production
					// accessor-modifier: private

						m_private.Visit (visitor, appData);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_4:
					// traverse syntax tree node associated with production
					// accessor-modifier: protected internal

						m_protected.Visit (visitor, appData);
						m_internal.Visit (visitor, appData);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_5:
					// traverse syntax tree node associated with production
					// accessor-modifier: internal protected

						m_internal.Visit (visitor, appData);
						m_protected.Visit (visitor, appData);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_6:
					// traverse syntax tree node associated with production
					// accessor-modifier: protected private

						m_protected.Visit (visitor, appData);
						m_private.Visit (visitor, appData);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_7:
					// traverse syntax tree node associated with production
					// accessor-modifier: private protected

						m_private.Visit (visitor, appData);
						m_protected.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_protected?.reparent (this);
			m_internal?.reparent (this);
			m_private?.reparent (this);
		}

		//
		// initialize object associated with syntax rule accessor-modifier
		//

		public void _init ()
		{
			m_protected = null;
			m_internal = null;
			m_private = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule accessor-modifier

		// counter of all nodes associated with syntax rule accessor-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule accessor-modifier
		[DataMember (Name = "m_protected")] public SyntaxTreeToken m_protected { get; private set; }
		[DataMember (Name = "m_internal")] public SyntaxTreeToken m_internal { get; private set; }
		[DataMember (Name = "m_private")] public SyntaxTreeToken m_private { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule accessor-modifier

		// delegate function (callback) prototype associated with syntax rule accessor-modifier
		public delegate bool accessor_modifier_Callback (SyntaxTreeCallbackReason reason, accessor_modifier.production_kind kind, accessor_modifier p_accessor_modifier);

		// event associated with syntax rule accessor-modifier
		public event accessor_modifier_Callback accessor_modifier_Event;

		// event trigger associated with syntax rule accessor-modifier
		public bool Raise_accessor_modifier_Event (SyntaxTreeCallbackReason reason, accessor_modifier.production_kind kind, accessor_modifier p_accessor_modifier)
		{
			bool? status = accessor_modifier_Event?.Invoke (reason, kind, p_accessor_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule accessor-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule accessor-modifier
		//

		public void Traverse (accessor_modifier p_accessor_modifier)
		{
			if (p_accessor_modifier.isLocked())
				return;
			p_accessor_modifier.dolock();
			accessor_modifier.production_kind kind = (accessor_modifier.production_kind) p_accessor_modifier.kind;
			p_accessor_modifier.turn_reset ();
			if (Raise_accessor_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_accessor_modifier))
			switch (kind)
			{
				case accessor_modifier.production_kind.g_accessor_modifier_1:
					// traverse syntax tree node associated with production
					// accessor-modifier: protected

				break;
				case accessor_modifier.production_kind.g_accessor_modifier_2:
					// traverse syntax tree node associated with production
					// accessor-modifier: internal

				break;
				case accessor_modifier.production_kind.g_accessor_modifier_3:
					// traverse syntax tree node associated with production
					// accessor-modifier: private

				break;
				case accessor_modifier.production_kind.g_accessor_modifier_4:
					// traverse syntax tree node associated with production
					// accessor-modifier: protected internal

				break;
				case accessor_modifier.production_kind.g_accessor_modifier_5:
					// traverse syntax tree node associated with production
					// accessor-modifier: internal protected

				break;
				case accessor_modifier.production_kind.g_accessor_modifier_6:
					// traverse syntax tree node associated with production
					// accessor-modifier: protected private

				break;
				case accessor_modifier.production_kind.g_accessor_modifier_7:
					// traverse syntax tree node associated with production
					// accessor-modifier: private protected

				break;
			}
			Raise_accessor_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_accessor_modifier);
			p_accessor_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule accessor-modifier
		//

		public void TraverseCommon (accessor_modifier p_accessor_modifier)
		{
			accessor_modifier.production_kind kind = (accessor_modifier.production_kind) p_accessor_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_accessor_modifier))
			switch (kind)
			{
				case accessor_modifier.production_kind.g_accessor_modifier_1:
					// traverse syntax tree node associated with production
					// accessor-modifier: protected

						TraverseCommon (p_accessor_modifier.m_protected);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_2:
					// traverse syntax tree node associated with production
					// accessor-modifier: internal

						TraverseCommon (p_accessor_modifier.m_internal);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_3:
					// traverse syntax tree node associated with production
					// accessor-modifier: private

						TraverseCommon (p_accessor_modifier.m_private);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_4:
					// traverse syntax tree node associated with production
					// accessor-modifier: protected internal

						TraverseCommon (p_accessor_modifier.m_protected);
						TraverseCommon (p_accessor_modifier.m_internal);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_5:
					// traverse syntax tree node associated with production
					// accessor-modifier: internal protected

						TraverseCommon (p_accessor_modifier.m_internal);
						TraverseCommon (p_accessor_modifier.m_protected);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_6:
					// traverse syntax tree node associated with production
					// accessor-modifier: protected private

						TraverseCommon (p_accessor_modifier.m_protected);
						TraverseCommon (p_accessor_modifier.m_private);
				break;
				case accessor_modifier.production_kind.g_accessor_modifier_7:
					// traverse syntax tree node associated with production
					// accessor-modifier: private protected

						TraverseCommon (p_accessor_modifier.m_private);
						TraverseCommon (p_accessor_modifier.m_protected);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_accessor_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule accessor-modifier

		//
		// create syntax tree node associated with production
		// accessor-modifier: protected

		//

		public accessor_modifier accessor_modifier_1 (SyntaxTreeToken p_token)
		{
			accessor_modifier p_accessor_modifier_ref = new accessor_modifier(p_token, 1);
			p_token.parent = p_accessor_modifier_ref;
			Raise_accessor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_modifier.production_kind.g_accessor_modifier_1, p_accessor_modifier_ref);
			return p_accessor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-modifier: internal

		//

		public accessor_modifier accessor_modifier_2 (SyntaxTreeToken p_token)
		{
			accessor_modifier p_accessor_modifier_ref = new accessor_modifier(p_token, 2);
			p_token.parent = p_accessor_modifier_ref;
			Raise_accessor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_modifier.production_kind.g_accessor_modifier_2, p_accessor_modifier_ref);
			return p_accessor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-modifier: private

		//

		public accessor_modifier accessor_modifier_3 (SyntaxTreeToken p_token)
		{
			accessor_modifier p_accessor_modifier_ref = new accessor_modifier(p_token, 3);
			p_token.parent = p_accessor_modifier_ref;
			Raise_accessor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_modifier.production_kind.g_accessor_modifier_3, p_accessor_modifier_ref);
			return p_accessor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-modifier: protected internal

		//

		public accessor_modifier accessor_modifier_4 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			accessor_modifier p_accessor_modifier_ref = new accessor_modifier(p_token, p_token_1, 4);
			p_token.parent = p_accessor_modifier_ref;
			p_token_1.parent = p_accessor_modifier_ref;
			Raise_accessor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_modifier.production_kind.g_accessor_modifier_4, p_accessor_modifier_ref);
			return p_accessor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-modifier: internal protected

		//

		public accessor_modifier accessor_modifier_5 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			accessor_modifier p_accessor_modifier_ref = new accessor_modifier(p_token, p_token_1, 5);
			p_token.parent = p_accessor_modifier_ref;
			p_token_1.parent = p_accessor_modifier_ref;
			Raise_accessor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_modifier.production_kind.g_accessor_modifier_5, p_accessor_modifier_ref);
			return p_accessor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-modifier: protected private

		//

		public accessor_modifier accessor_modifier_6 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			accessor_modifier p_accessor_modifier_ref = new accessor_modifier(p_token, p_token_1, 6);
			p_token.parent = p_accessor_modifier_ref;
			p_token_1.parent = p_accessor_modifier_ref;
			Raise_accessor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_modifier.production_kind.g_accessor_modifier_6, p_accessor_modifier_ref);
			return p_accessor_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-modifier: private protected

		//

		public accessor_modifier accessor_modifier_7 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			accessor_modifier p_accessor_modifier_ref = new accessor_modifier(p_token, p_token_1, 7);
			p_token.parent = p_accessor_modifier_ref;
			p_token_1.parent = p_accessor_modifier_ref;
			Raise_accessor_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_modifier.production_kind.g_accessor_modifier_7, p_accessor_modifier_ref);
			return p_accessor_modifier_ref;
		}
		#endregion
	};
}
